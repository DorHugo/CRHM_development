using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
[Authorize(Roles = "Organisatie")]
public class OrganizationsController(
    IRecruitmentManager recruitmentManager,
    IOptionManager optionManager,
    IQuestionGroupManager questionGroupManager,
    IQuestionManager questionManager,
    ICodeManager codeManager,
    IPanelManager panelManager,
    UserManager userManager,
    IOrganizationManager organizationManager,
    IProvincieInCijfersApiClient apiClient)
    : Controller
{
    private async Task<UnauthorizedResult?> ValidateTenant(Guid recruitmentId)
    {
        var recruitment = recruitmentManager.GetRecruitmentWithPanel(recruitmentId);
        var user = await userManager.GetUserAsync(User);
        if (user == null || recruitment.Panel == null) return Unauthorized();

        if (recruitment.Panel.TenantId != user.TenantId) return Unauthorized();

        return null;
    }


    [HttpGet("GetGemeentes")]
    public async Task<IActionResult> GetGemeentes()
    {
        var gemeentes = await apiClient.GetGemeentes();
        return Ok(gemeentes);
    }

    [HttpGet("GetGroteGemeente/{gemeenteCode}")]
    public async Task<IActionResult> GetGemeentes(string gemeenteCode)
    {
        var groteGemeete = await apiClient.GetAmountOfResidentsInGemeente(gemeenteCode);
        return Ok(groteGemeete);
    }


    [HttpPost("AddDocument/{panelId}")]
    public async Task<IActionResult> AddDocument(Guid panelId, DocumentDto dto)
    {
        if (dto.PdfFile.Length == 0)
            return BadRequest("PDF-bestand ontbreekt of is leeg.");

        using var memoryStream = new MemoryStream();
        await dto.PdfFile.CopyToAsync(memoryStream);

        var fileType = string.Empty;

        switch (dto.PdfFile.ContentType)
        {
            case "application/pdf":
                fileType = ".pdf";
                break;
            case "application/.docx":
                fileType = ".docx";
                break;
            case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                fileType = ".docx";
                break;
            case "text/plain":
                fileType = ".txt";
                break;
        }

        var document = organizationManager.AddDocumentToPanel(dto.Title, memoryStream.ToArray(), fileType, panelId,
            dto.CreatedAt, dto.Visibility);
        return CreatedAtAction(nameof(AddDocument), new { id = document.DocumentId }, document);
    }

    [HttpDelete("DeleteDocument/{id}")]
    public IActionResult DeleteDocument(Guid id)
    {
        organizationManager.DeleteDocumentById(id);
        return NoContent();
    }

    [HttpPost("AddQuestion/{questionGroupId}")]
    public async Task<IActionResult> AddQuestion(Guid questionGroupId, [FromBody] QuestionDto dto)
    {
        var newQuestion = await questionManager.AddAsync(q =>
        {
            q.QuestionGroupId = questionGroupId;
            q.QuestionText = dto.QuestionText ?? "No Question Text Provided";
            q.Options = dto.OptionIds?.Select(o => new Option { OptionText = o.Text! }).ToList() ?? new List<Option>();
        });

        return Ok(newQuestion.QuestionId);
    }

    [HttpPut("changePercentageQuestionGroup/{questionGroupId}/{Percentage}")]
    public async Task<IActionResult> ChangePercentageQuestionGroup(Guid questionGroupId, int percentage)
    {
        var questionGroup = await questionGroupManager.GetByIdAsync(questionGroupId);
        if (questionGroup == null)
            return NotFound("Question group not found");

        questionGroup.Percentage = percentage;
        await questionGroupManager.ChangeAsync(questionGroup);
        return Ok();
    }

    [HttpDelete("deleteQuestionGroup/{questionGroupId}")]
    public async Task<IActionResult> DeleteQuestionGroup(Guid questionGroupId)
    {
        var questionGroup = await questionGroupManager.GetByIdAsync(questionGroupId);
        if (questionGroup == null)
            return NotFound("Question group not found");
        await questionGroupManager.RemoveAsync(questionGroup);
        return Ok();
    }

    [HttpGet("GetNavbar")]
    public async Task<IActionResult> Navbar()
    {
        var selectedPanel = Request.Cookies["SelectedPanel"];
        if (!Guid.TryParse(selectedPanel, out var selectedPanelId))
            return BadRequest();
        var panel = await panelManager.GetByIdAsync(selectedPanelId);
        return PartialView("_Navbar", panel);
    }

    [HttpPost("AddTimeLine/{panelId}")]
    public IActionResult AddTimeLine(Guid panelId, [FromBody] TimeLineDto dto)
    {
        if (!TryValidateModel(dto) || dto.Title == null || dto.Context == null) return BadRequest();
        panelManager.AddTimeLine(panelId, dto.Title, dto.Context, dto.PostTime, dto.BidningId, dto.BindingName);
        return Created();
    }

    [HttpPost("CreateAnnouncement")]
    public async Task<IActionResult> CreateAnnouncement([FromBody] AnnouncementDto dto)
    {
        var panel = await panelManager.GetByIdAsync(dto.PanelId);
        if (panel == null)
            return NotFound("Panel not found");
        await organizationManager.AddNewAnnouncement(dto.Title, dto.Description, panel);

        return Created();
    }

    #region Rekruting

    [HttpPost("AddQuestionGroup")]
    public async Task<IActionResult> AddQuestionGroup([FromBody] RecruitmentViewModel dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await ValidateTenant(dto.RecruitmentId);
        if (result != null) return result;

        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var tenantId = user.TenantId;
        var newQuestionGroupName = dto.QuestionGroupName;
        var newQuestionGroupPercentage = dto.QuestionGroupPercentage;
        var newQuestionGroupRecruitmentId = dto.RecruitmentId;
        var newQuestionGroup = await questionGroupManager.AddAsync(qg =>
        {
            qg.Name = newQuestionGroupName ?? "No Name Given";
            qg.Percentage = newQuestionGroupPercentage;
            qg.RecruitmentId = newQuestionGroupRecruitmentId;
            qg.isLotingGroup = true;
            qg.isExtraQuestions = false;
            qg.TenantId = tenantId;
        });

        if (dto.DefaultQuestions == null || !dto.DefaultQuestions.Any())
            return BadRequest("No default questions provided.");
        foreach (var questionOption in dto.DefaultQuestions)
        {
            if (questionOption.OptionIds == null || !questionOption.OptionIds.Any())
                return BadRequest("Invalid question or options provided.");
            var option = await optionManager.GetByIdAsync((Guid)questionOption.OptionIds.First().OptionIds!);
            var question = await questionManager.GetByIdAsync((Guid)questionOption.QuestionId!);
            var questionGroup = await questionGroupManager.GetByIdAsync(newQuestionGroup.QuestionGroupId);
            if (question == null || option == null || questionGroup == null)
                return BadRequest("Invalid question or option ID provided.");
            await questionManager.AddNewUsedQuestionAsync(questionGroup, question, option, user);
        }

        return Ok(newQuestionGroup.QuestionGroupId);
    }


    [HttpPost("AddExtraQuestion/{recruitmentId}")]
    public async Task<ActionResult<Guid>> AddExtraQuestions(Guid recruitmentId, [FromBody] QuestionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var result = await ValidateTenant(recruitmentId);
        if (result != null) return result;

        var extraQuestions = await questionManager.GetExtraQuestionFromRecruitmentId(recruitmentId);

        if (extraQuestions is null) return NotFound();

        if (dto.QuestionText is null || dto.OptionIds is null)
            return BadRequest();

        var addedQuestion = await questionManager.AddAsync(q =>
        {
            q.QuestionText = dto.QuestionText;
            q.QuestionGroup = extraQuestions;

            foreach (var optDto in dto.OptionIds)
                q.Options.Add(new Option
                {
                    OptionId = Guid.NewGuid(),
                    OptionText = optDto.Text ?? "No Text Provided"
                });
        });
        
        extraQuestions.Questions.Add(addedQuestion);
        
        await questionGroupManager.ChangeAsync(extraQuestions);
        
        return Ok(addedQuestion.QuestionId);
    }


    [HttpDelete("DeleteExtraQuestion/{questionId}")]
    public async Task<ActionResult> DeleteExtraQuestion(string questionId)
    {
        if (!Guid.TryParse(questionId, out var questionGuid))
            return BadRequest("Invalid question ID format");

        var question = await questionManager.GetByIdAsync(questionGuid);
        if (question == null)
            return NotFound("Question not found");

        var options = await questionManager.GetOptionsByQuestionId(question.QuestionId);
        foreach (var option in options) await optionManager.RemoveAsync(option);
        await questionManager.RemoveAsync(question);

        return Ok();
    }

    [HttpPut("UpdateGemeenteEnSizeOfRecruitment")]
    public async Task<ActionResult> UpdateGemeenteEnSizeOfRecruitment([FromBody] RecruitmentViewModel dto)
    {
        var recruitment = await recruitmentManager.GetByIdAsync(dto.RecruitmentId);
        if (recruitment == null)
            return NotFound("Recruitment not found");

        recruitment.Gemeente = dto.Gemeente;
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment;
        await recruitmentManager.ChangeAsync(recruitment);

        return Ok();
    }

    [HttpGet("GetQuestionGroupInformation/{questionGroupId}")]
    public async Task<IActionResult> GetQuestionGroupInformation(Guid questionGroupId)
    {
        var usedQuestion = await questionManager.GetUsedQuestionsOfQuestionGroup(questionGroupId);

        return Ok(usedQuestion.Select(b => new RecruitmentViewModel
        {
            QuestionGroupName = b.QuestionGroup?.Name,
            DefaultQuestions = new[]
            {
                new QuestionDto
                {
                    QuestionText = b.Question.QuestionText,
                    OptionIds = new[]
                    {
                        new OptionsDto
                        {
                            Text = b.Question.Options.First().OptionText
                        }
                    }
                }
            }
        }));
    }

    [HttpPost("finishRekruitment")]
    public async Task<ActionResult<Question>> FinishRekruitment([FromBody] RecruitmentViewModel dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        if (dto.SizeOfRecruitment == null || dto.SizeOfRecruitment == 0)
            return BadRequest("Invalid Size Of Recruitment");

        var gemeentes = await apiClient.GetGemeentes();

        if (string.IsNullOrEmpty(dto.Gemeente) || gemeentes.All(g => g.Name != dto.Gemeente))
            return BadRequest("Invalid Gemeente");

        var recruitment = recruitmentManager.GetRecruitmentWithPanel(dto.RecruitmentId);
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment * 10;
        recruitment.Gemeente = dto.Gemeente;

        if (!recruitment.DefaultQuestionsGroups.Any())
            return BadRequest("Invalid GeenQuestionGroups");


        foreach (var defaultQuestion in recruitment.DefaultQuestionsGroups)
            if (defaultQuestion.isLotingGroup)
            {
                var amount = recruitment.SizeOfRecruitment * (defaultQuestion.Percentage / 100.0);
                if (amount == null) return BadRequest();
                var succeeded = await recruitmentManager.GenerateCodesAsync((int)amount, defaultQuestion);
                if (succeeded == false) return BadRequest();
            }

        await recruitmentManager.ChangeAsync(recruitment);
        return Ok();
    }

    #endregion

    #region Codes

    [HttpGet("GetNextOrPreviousTenCodes/{questionGroupId}/{currentPosition}")]
    public ActionResult GetNextTenCodes(Guid questionGroupId, int currentPosition)
    {
        var codes = questionManager.GetNextTenCodesFromQuestionGroupId(questionGroupId, currentPosition);
        return Ok(codes.Select(c => new CodesDto
        {
            Code = c.Value,
            Used = c.SignedUp
        }));
    }

    [HttpGet("DownloadCSVCodes/{questionGroupId}")]
    public FileContentResult DownloadCsvCodes(Guid questionGroupId)
    {
        var codes = codeManager.GetCodesFromQuestionGroup(questionGroupId);
        var usedQuestions = questionManager.GetUsedQuestionsOfQuestionGroup(questionGroupId).GetAwaiter().GetResult();
        var csv = new StringBuilder();
        var questions = "";
        var options = "";
        var loginWithCodeLink = userManager.GetUrlForView("Account/SignUpPanelLid");
        var downLoadQrCodeLink = userManager.GetUrlForView("Account/QrCode");
        var enumerable = usedQuestions as UsedQuestion[] ?? usedQuestions.ToArray();
        foreach (var question in enumerable)
        {
            questions += "," + question.Question.QuestionText;
            options += "," + question.Option.OptionText;
        }

        csv.AppendLine("Code,Used,Login_URL,DownloadQrCode_URL" + questions);

        foreach (var code in codes)
            csv.AppendLine(
                $"{code.Value},{code.SignedUp},{loginWithCodeLink}/{code.Value},{downLoadQrCodeLink}/{code.Value}" +
                options);

        var buffer = Encoding.UTF8.GetBytes(csv.ToString());

        return File(buffer, "text/csv", enumerable.First().QuestionGroup?.Name + ".csv");
    }

    #endregion

    #region FinalLoting

    [HttpGet("GetQuestionGroups/{recruitmentId}")]
    public async Task<IActionResult> GetQuestionGroups(Guid recruitmentId)
    {
        var questiongroups = await questionManager.GetQuestionGroupsByRecruitmentId(recruitmentId);

        return Ok(questiongroups.Select(q => new LotingDto
        {
            LotingId = q.QuestionGroupId.ToString(),
            Name = q.Name,
            AantalDeelnemers = q.Codes.Count(c => c.Participating),
            AantalNietAangemeld = q.Codes.Count(c => !c.SignedUp),
            AantalAfgewezen = q.Codes.Count(c => c.SignedUp && !c.Participating)
        }));
    }

    [HttpPost("startFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> StartFinalLoting(Guid recruitmentId)
    {
        var questionGroupIds = new List<string>();

        if (questionGroupIds == null) throw new ArgumentNullException(nameof(questionGroupIds));

        var questiongroups = await questionManager.GetQuestionGroupsByRecruitmentId(recruitmentId);
        var recruitmentSize = await recruitmentManager.GetByIdAsync(recruitmentId);
        if (recruitmentSize == null)
            return BadRequest("Recruitment not found");

        var questionGroups = questiongroups.ToList();
        foreach (var questionGroup in questionGroups)
        {
            var amountForThatgroup = recruitmentSize.SizeOfRecruitment * (questionGroup.Percentage / 100.0) / 10;
            var amountParticipating = questionGroup.Codes.Count(c => c.Participating);
            if (amountParticipating < amountForThatgroup)
                questionGroupIds.Add(questionGroup.Name);
        }

        if (!questionGroupIds.IsNullOrEmpty())
            return BadRequest(questionGroupIds);

        var recruitment = await recruitmentManager.GetPanelFromRecruitmentId(recruitmentId);
        if (recruitment == null || recruitment.Panel == null)
            return BadRequest();

        foreach (var codes in questionGroups)
        {
            var amountForThatgroup = recruitmentSize.SizeOfRecruitment * (codes.Percentage / 100.0) / 10;
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(x => x.Value)
                .Take((int)amountForThatgroup!).ToList();

            foreach (var code in randomItems)
            {
                var user = await userManager.GetUserByCode(code);
                if (user == null)
                    continue;
                var result = await userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panelLidRole = await userManager.GetPanelLidRoleAsync();
                user.Roles = panelLidRole;
                user.Role = Role.PanelLid;
                await userManager.UpdateAsync(user);
                await panelManager.AddUserToPanelAsync(false, user, recruitment.Panel);
            }
        }

        recruitment.IsFinished = true;
        await recruitmentManager.ChangeAsync(recruitment);

        panelManager.SendMailsTooPanelParticipantsAsync(recruitment.Panel,
            "Bevestiging deelname aan het burgerpanel",
            $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"" />
  <title>Welkom bij het Burgerpanel</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f4;
      font-family: Arial, sans-serif;
      color: #333333;
    }}
    .email-container {{
      max-width: 600px;
      margin: 40px auto;
      background-color: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .email-header {{
      background-color: #005b96;
      padding: 20px;
      text-align: center;
    }}
    .email-header h1 {{
      margin: 0;
      font-size: 24px;
      color: #ffffff;
      font-weight: normal;
    }}
    .email-body {{
      padding: 20px 30px;
      line-height: 1.6;
    }}
    .email-body p {{
      margin: 0 0 16px;
    }}
    .cta-button {{
      display: inline-block;
      margin: 20px 0;
      padding: 12px 24px;
      background-color: #007acc;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 4px;
      font-size: 16px;
      font-weight: bold;
    }}
    .cta-button:hover {{
      background-color: #005b96;
    }}
    .email-footer {{
      background-color: #f0f0f0;
      padding: 15px 30px;
      font-size: 14px;
      color: #777777;
    }}
    .email-footer p {{
      margin: 0;
    }}
  </style>
</head>

<body>
  <div class=""email-container"">
    <!-- Header -->
    <div class=""email-header"">
      <h1>Welkom bij het Burgerpanel</h1>
    </div>

    <!-- Body -->
    <div class=""email-body"">
      <p>Geachte <strong>[Naam]</strong>,</p>

      <p>
        Met plezier informeren wij u dat u bent geselecteerd om deel te nemen aan ons burgerpanel. 
        Wij heten u van harte welkom en danken u voor uw bereidheid om bij te dragen aan een representatieve en betrokken samenleving.
      </p>

      <p>
        Als panellid krijgt u de kans om uw mening te geven over uiteenlopende maatschappelijke thema’s. 
        Uw deelname helpt ons beleid en besluitvorming beter af te stemmen op de wensen en behoeften van inwoners zoals uzelf.
      </p>

      <p>
        Op uw persoonlijke dashboard vindt u meer informatie over het burgerpanel en de eerstvolgende stappen:
      </p>

      <a 
        href=""{userManager.GetUrlForView("PanelLid/Dashboard")}"" 
        class=""cta-button""
        target=""_blank""
        rel=""noopener""
      >
        Naar uw dashboard
      </a>

      <p>
        Wij kijken uit naar uw betrokken inbreng en danken u nogmaals voor uw deelname.
      </p>

      <p>
        Met vriendelijke groet,<br />
        Het Burgerpanelteam<br />
        <em>[Naam organisatie]</em>
      </p>
    </div>

    <!-- Footer -->
    <div class=""email-footer"">
      <p>
        U ontvangt deze e-mail omdat u bent geselecteerd voor ons burgerpanel. 
        Voor vragen kunt u contact opnemen via <a href=""mailto:info@organisatie.nl"">info@organisatie.nl</a>.
      </p>
    </div>
  </div>
</body>
</html>
");
        return Ok();
    }

    [HttpPost("ForceFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> ForceFinalLoting(Guid recruitmentId)
    {
        var questiongroups = await questionManager.GetQuestionGroupsByRecruitmentId(recruitmentId);
        var currentSizeOfrecruitmentSize = await recruitmentManager.GetCurrentSizeOfRecruitmentAsync(recruitmentId);

        var recruitment = await recruitmentManager.GetPanelFromRecruitmentId(recruitmentId);
        if (recruitment == null || recruitment.Panel == null)
            return BadRequest();

        foreach (var questionGroup in questiongroups)
        {
            if (questionGroup.Percentage == null)
                return BadRequest();

            var amountForThatgroup = currentSizeOfrecruitmentSize * ((int)questionGroup.Percentage / 100.0);
            var roundedAmount = (int)Math.Ceiling(amountForThatgroup); // This rounds up to the nearest integer
            var randomItems = questionGroup.Codes.Where(c => c.Participating).OrderBy(x => x.Value)
                .Take(roundedAmount).ToList();

            foreach (var code in randomItems)
            {
                var user = await userManager.GetUserByCode(code);
                if (user == null)
                    continue;
                var result = await userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panelLidRole = await userManager.GetPanelLidRoleAsync();
                user.Roles = panelLidRole;
                user.Role = Role.PanelLid;
                await userManager.UpdateAsync(user);
                await panelManager.AddUserToPanelAsync(false, user, recruitment.Panel);
            }
        }

        recruitment.IsFinished = true;
        await recruitmentManager.ChangeAsync(recruitment);
        return Ok();
    }

    #endregion


    #region Enquete

    [HttpPost("AddEnqueteQuestion/{enqueteId}")]
    public async Task<ActionResult<Guid>> AddEnqueteQuestion(Guid enqueteId, [FromBody] QuestionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var enquete = await panelManager.GetEnqueteById(enqueteId);
        if (enquete == null)
            return NotFound("Enquete not found");

        var question = await questionManager.AddAsync(q =>
        {
            q.QuestionText = dto.QuestionText ?? "No Question Text Provided";
            q.Options = dto.OptionIds?.Select(o => new Option
            {
                OptionText = o.Text!
            }).ToList() ?? new List<Option>();
            q.Enquete = enquete;
        });

        return Ok(question.QuestionId);
    }

    [HttpDelete("DeleteEnqueteQuestion/{questionId}")]
    public async Task<ActionResult<Guid>> DeleteEnqueteQuestion(Guid questionId)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var question = await questionManager.GetByIdAsync(questionId);
        if (question == null)
            return NotFound("Question not found");

        var option = await questionManager.GetOptionsByQuestionId(questionId);
        foreach (var option1 in option) await optionManager.RemoveAsync(option1);

        await questionManager.RemoveAsync(question);
        return Ok();
    }

    #endregion
}