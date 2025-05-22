using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class OrganizationsController(
    IRecruitmentManager recruitmentManager,
    IOptionManager optionManager,
    IQuestionGroupManager questionGroupManager,
    IQuestionManager questionManager,
    ICodeManager codeManager,
    IPanelManager panelManager,
    UserManager userManager,
    IOrganizationManager organizationManager,
    LoggerFactory loggerFactory)
    : Controller
{
    private readonly Logger<OrganizationsController> _logger = new(loggerFactory);

    private async Task<UnauthorizedResult?> ValidateTenant(Guid recruitmentId)
    {
        var recruitment = recruitmentManager.GetRecruitmentWithPanel(recruitmentId);
        var user = await userManager.GetUserAsync(User);
        if (user == null || recruitment.Panel == null) return Unauthorized();

        if (recruitment.Panel.TenantId != user.TenantId) return Unauthorized();

        return null;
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
    public Task<IActionResult> DeleteDocument(Guid id)
    {
        organizationManager.DeleteDocumentById(id);
        return Task.FromResult<IActionResult>(NoContent());
    }

    [HttpPost("AddQuestion/{questionGroupId}")]
    public async Task<IActionResult> AddQuestion(Guid questionGroupId, [FromBody] QuestionDto dto)
    {
        if (dto.OptionIds == null || dto.QuestionId == null || dto.QuestionText == null)
        {
            return BadRequest();
        }

        var newQuestion = await questionManager.AddAsync(q =>
        {
            q.QuestionGroupId = questionGroupId;
            q.QuestionText = dto.QuestionText;
            q.Options = dto.OptionIds.Select(o => new Option { OptionText = o.Text ?? string.Empty }).ToList();
        });

        return Ok(newQuestion.QuestionId);
    }


    [HttpPost("UpdateProjectPagine")]
    public async Task<IActionResult> UpdateProjectPagine([FromBody] ProjectPaginaDto projectPagina)
    {
        var document = await panelManager.GetProjectPaginaDocumentFromPanelId(projectPagina.PanelId);
        if (document == null)
        {
            return NotFound();
        }

        document.Data = Encoding.UTF8.GetBytes($"{projectPagina.Title}\n{projectPagina.Description}");
        await organizationManager.ChangeDocumentAsync(document);

        return Ok();
    }

    [HttpPost("changePercentageQuestionGroup/{questionGroupId}/{Percentage}")]
    public async Task<IActionResult> ChangePercentageQuestionGroup(Guid questionGroupId, int percentage)
    {
        var questionGroup = await questionGroupManager.GetByIdAsync(questionGroupId);
        questionGroup.Percentage = percentage;
        await questionGroupManager.ChangeAsync(questionGroup);
        return Ok();
    }

    [HttpPost("deleteQuestionGroup/{questionGroupId}")]
    public async Task<IActionResult> DeleteQuestionGroup(Guid questionGroupId)
    {
        var questionGroup = await questionGroupManager.GetByIdAsync(questionGroupId);
        await questionGroupManager.RemoveAsync(questionGroup);
        return Ok();
    }

    #region Rekruting

    [HttpPost("AddQuestionGroup")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> AddQuestionGroup([FromBody] RecruitmentViewModel dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await ValidateTenant(dto.RecruitmentId);
        if (result != null) return result;

        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        if (dto.DefaultQuestions == null)
        {
            return BadRequest();
        }

        try
        {
            var tenantId = user.TenantId;
            var newQuestionGroupName = dto.QuestionGroupName;
            var newQuestionGroupPercentage = dto.QuestionGroupPercentage;
            var newQuestionGroupRecruitmentId = dto.RecruitmentId;
            var newQuestionGroup = await questionGroupManager.AddAsync(qg =>
            {
                qg.Name = newQuestionGroupName ?? throw new InvalidOperationException();
                qg.Percentage = newQuestionGroupPercentage;
                qg.RecruitmentId = newQuestionGroupRecruitmentId;
                qg.isLotingGroup = true;
                qg.isExtraQuestions = false;
                qg.TenantId = tenantId;
            });

            foreach (var questionOption in dto.DefaultQuestions)
            {
                var option = await optionManager.GetByIdAsync(
                    (Guid)(questionOption.OptionIds ?? throw new InvalidOperationException()).First().OptionIds!);
                var question = await questionManager.GetByIdAsync((Guid)questionOption.QuestionId!);
                var questionGroup = await questionGroupManager.GetByIdAsync(newQuestionGroup.QuestionGroupId);
                await questionManager.AddNewUsedQuestionAsync(questionGroup, question, option, user);
            }

            return Ok(newQuestionGroup.QuestionGroupId);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }


    [HttpPost("AddExtraQuestion/{recruitmentId}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<ActionResult<Guid>> AddExtraQuestions(Guid recruitmentId, [FromBody] QuestionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var result = await ValidateTenant(recruitmentId);
        if (result != null) return result;

        var extraQuestions = await questionManager.GetExtraQuestionFromRecruitmentId(recruitmentId);

        await questionGroupManager.ChangeAsync(extraQuestions);

        if (dto.QuestionText is null || dto.OptionIds is null)
            return BadRequest();

        var addedQuestion = await questionManager.AddAsync(q =>
        {
            q.QuestionText = dto.QuestionText;
            q.QuestionGroup = extraQuestions;

            foreach (var optDto in dto.OptionIds)
                if (optDto.Text != null)
                {
                    q.Options.Add(new Option
                    {
                        OptionId = Guid.NewGuid(),
                        OptionText = optDto.Text
                    });
                }
        });

        return Ok(addedQuestion.QuestionId);
    }


    [HttpDelete("DeleteExtraQuestion/{questionId}")]
    public async Task<ActionResult> DeleteExtraQuestion(string questionId)
    {
        if (!Guid.TryParse(questionId, out var questionGuid))
            return BadRequest("Invalid question ID format");

        var question = await questionManager.GetByIdAsync(questionGuid);
        var options = await questionManager.GetOptionsByQuestionId(question.QuestionId);
        foreach (var option in options) await optionManager.RemoveAsync(option);
        await questionManager.RemoveAsync(question);

        return Ok();
    }

    [HttpPost("UpdateGemeenteEnSizeOfRecruitment")]
    public async Task<ActionResult> UpdateGemeenteEnSizeOfRecruitment([FromBody] RecruitmentViewModel dto)
    {
        var recruitment = await recruitmentManager.GetByIdAsync(dto.RecruitmentId);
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
            DefaultQuestions =
            [
                new QuestionDto
                {
                    QuestionText = b.Question.QuestionText,
                    OptionIds =
                    [
                        new OptionsDto
                        {
                            Text = b.Question.Options.First().OptionText
                        }
                    ]
                }
            ]
        }));
    }

    [HttpPost("finishRekruitment")]
    public async Task<ActionResult<Question>> FinishRekruitment([FromBody] RecruitmentViewModel dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var recruitment = recruitmentManager.GetRecruitmentWithPanel(dto.RecruitmentId);
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment * 10;
        recruitment.Gemeente = dto.Gemeente;

        foreach (var defaultQuestion in recruitment.DefaultQuestionsGroups)
            if (defaultQuestion.isLotingGroup && recruitment.SizeOfRecruitment != null &&
                defaultQuestion.Percentage != null)
            {
                var amount = recruitment.SizeOfRecruitment * (defaultQuestion.Percentage / 100.0);
                var succeeded = await recruitmentManager.GenerateCodesAsync((int)amount, defaultQuestion);
                if (succeeded == false) return BadRequest();
            }

        await recruitmentManager.ChangeAsync(recruitment);
        return Ok();
    }

    [HttpGet("GetAllQuestionGroups/{recruitmentId}")]
    public Task<IActionResult> GetAllQuestionGroups(Guid recruitmentId)
    {
        var defaultQuestionGroups = recruitmentManager.GetQuestionGroupsByRecruitmentId(recruitmentId);
        var extraQuestionsGroup = recruitmentManager.GetExtraQuestionFromRecruitmentId(recruitmentId);
        return Task.FromResult<IActionResult>(Ok());
    }

    #endregion

    #region Codes

    [HttpGet("GetNextOrPreviousTenCodes/{questionGroupId}/{currentPosition}")]
    public Task<ActionResult> GetNextTenCodes(Guid questionGroupId, int currentPosition)
    {
        var codes = questionManager.GetNextTenCodesFromQuestionGroupId(questionGroupId, currentPosition);
        return Task.FromResult<ActionResult>(Ok(codes.Select(c => new CodesDto
        {
            Code = c.Value,
            Used = c.SignedUp
        })));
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
        var usedQuestionsList = usedQuestions.ToList();
        foreach (var question in usedQuestionsList)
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

        return File(buffer, "text/csv", usedQuestionsList.First().QuestionGroup!.Name + ".csv");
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
        List<string> questionGroupIds = new List<string>();

        var questiongroups = await questionManager.GetQuestionGroupsByRecruitmentId(recruitmentId);
        var recruitmentSize = await recruitmentManager.GetByIdAsync(recruitmentId);

        var questionGroups = questiongroups.ToList();
        foreach (var questionGroup in questionGroups)
        {
            var amountForThatgroup = recruitmentSize.SizeOfRecruitment * (questionGroup.Percentage / 100.0) / 10;
            var amountParticipating = questionGroup.Codes.Where(c => c.Participating).Count();
            if (amountParticipating < amountForThatgroup)
                questionGroupIds.Add(questionGroup.QuestionGroupId.ToString());
        }

        //TODO wanneer finale oplevering dit uitcommenten
        /*if (!questionGroupIds.IsNullOrEmpty())
            return BadRequest(questionGroupIds);*/

        var recruitment = await recruitmentManager.GetPanelFromRecruitmentId(recruitmentId);
        foreach (var codes in questionGroups)
        {
            var amountForThatgroup = recruitmentSize.SizeOfRecruitment * (codes.Percentage / 100.0) / 10;
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(_ => Guid.NewGuid())
                .Take((int)amountForThatgroup!).ToList();

            foreach (var code in randomItems)
            {
                var user = await userManager.GetUserByCode(code);
                if (user == null)
                {
                    return BadRequest();
                }

                var result = await userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panelLidRole = await userManager.GetRoleByNameAsync();
                user.Roles = panelLidRole;
                await userManager.UpdateAsync(user);
                if (recruitment?.Panel == null)
                {
                    return BadRequest();
                }

                await panelManager.AddUserToPanelAsync(false, user, recruitment.Panel);
            }
        }

        if (recruitment?.Panel == null)
        {
            _logger.LogWarning(
                "Recruitment panel is null when attempting to send a mail regarding final draw. Mail will not be send.");
        }
        else
        {
            panelManager.SendMailsTooPanelParticipantsAsync(recruitment.Panel,
                "Bevestiging deelname aan het burgerpanel",
                $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
</head>
<body style=""font-family: Arial, sans-serif; line-height:1.5; color:#333;"">
  <p>Geachte <strong>[Naam]</strong>,</p>

  <p>
    Met plezier informeren wij u dat u bent geselecteerd om deel te nemen aan ons burgerpanel.
    Wij heten u van harte welkom en danken u voor uw bereidheid om bij te dragen aan een
    representatieve en betrokken samenleving.
  </p>

  <p>
    Als panellid krijgt u de kans om uw mening te geven over uiteenlopende maatschappelijke thema’s.
    Uw deelname helpt ons beleid en besluitvorming beter af te stemmen op de wensen en behoeften
    van inwoners zoals uzelf.
  </p>

  <p>
    Op uw persoonlijke dashboard vindt u meer informatie over het burgerpanel en de eerstvolgende stappen:
  </p>

  <p style=""text-align:center; margin:20px 0;"">
    <a href=""{userManager.GetUrlForView("PanelLid/Dashboard")}"" 
       style=""background-color:#0056b3; color:#ffffff; text-decoration:none;
              padding:10px 20px; border-radius:4px; display:inline-block;"">
      Naar uw dashboard
    </a>
  </p>

  <p>
    Wij kijken uit naar uw betrokken inbreng en danken u nogmaals voor uw deelname.
  </p>

  <p style=""margin-top:30px;"">
    Met vriendelijke groet,<br>
    Het Burgerpanelteam<br>
    <em>[Naam organisatie]</em>
  </p>
</body>
</html>");
        }

        return Ok();
    }

    [HttpPost("ForceFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> ForceFinalLoting(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out var recruitmentGuid)) return BadRequest("Ongeldige RecruitmentId.");


        var questiongroups = await questionManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
        var currentSizeOfrecruitmentSize = await recruitmentManager.GetCurrentSizeOfRecruitment(recruitmentGuid);

        foreach (var codes in questiongroups)
        {
            var amountForThatgroup = currentSizeOfrecruitmentSize * (codes.Percentage / 100.0);
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(_ => Guid.NewGuid())
                .Take((int)amountForThatgroup!).ToList();

            foreach (var code in randomItems)
            {
                var user = await userManager.GetUserByCode(code);
                if (user != null)
                {
                    var result = await userManager.AddToRoleAsync(user,
                        "PanelLid");
                    if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                    var recruitment = await recruitmentManager.GetPanelFromRecruitmentId(recruitmentGuid);
                    if (recruitment?.Panel != null)
                    {
                        await panelManager.AddUserToPanelAsync(false, user, recruitment.Panel);
                    }
                    else
                    {
                        _logger.LogWarning("Recruitment panel is empty");
                    }
                }
                else
                {
                    _logger.LogWarning("User in force final draw is empty when getting user from code");
                }
            }
        }

        return Ok();
    }

    #endregion

    #region Enquete

    [HttpPost("AddEnqueteQuestion/{enqueteId}")]
    public async Task<ActionResult<Guid>> AddEnqueteQuestion(Guid enqueteId, [FromBody] QuestionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        if (dto.OptionIds == null || dto.QuestionId == null || dto.QuestionText == null)
        {
            return BadRequest();
        }

        var enquete = await panelManager.GetEnqueteById(enqueteId);
        var question = await questionManager.AddAsync(q =>
        {
            q.QuestionText = dto.QuestionText;
            q.Options = dto.OptionIds.Select(o => new Option
            {
                OptionText = o.Text ?? throw new InvalidOperationException()
            }).ToList();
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
        var option = await questionManager.GetOptionsByQuestionId(questionId);
        foreach (var option1 in option) await optionManager.RemoveAsync(option1);

        await questionManager.RemoveAsync(question);
        return Ok();
    }

    [HttpGet("GetEnqueteQuestionStats/{EnqueteId}")]
    public async Task<IActionResult> GetEnqueteQuestionStats(Guid enqueteId)
    {
        var enquete = await panelManager.GetEnqueteById(enqueteId);

        List<QuestionStatsDto> questionStats = new List<QuestionStatsDto>();

        enquete?.Questions.ForEach(async void (q) =>
        {
            var questionStat = new QuestionStatsDto
            {
                QuestionText = q.QuestionText,
                QuestionId = q.QuestionId
            };
            foreach (var o in q.Options)
            {
                var option = new OptionStatsDto
                {
                    OptionText = o.OptionText,
                    AmountChosen = await questionManager.GetAmountOptionChosenInEnqueteFromOptionId(o.OptionId)
                };
                questionStat.Options.Add(option);
                questionStat.TotalAnswers += option.AmountChosen;
            }

            questionStats.Add(questionStat);
        });

        return Ok(questionStats);
    }

    #endregion
}