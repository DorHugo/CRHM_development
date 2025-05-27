using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelDomain.Recruitment;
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
    public Task<IActionResult> DeleteDocument(Guid id)
    {
        organizationManager.DeleteDocumentById(id);
        return Task.FromResult<IActionResult>(NoContent());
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

    [HttpPost("changePercentageQuestionGroup/{questionGroupId}/{Percentage}")]
    public async Task<IActionResult> ChangePercentageQuestionGroup(Guid questionGroupId, int percentage)
    {
        var questionGroup = await questionGroupManager.GetByIdAsync(questionGroupId);
        if (questionGroup == null)
            return NotFound("Question group not found");

        questionGroup.Percentage = percentage;
        await questionGroupManager.ChangeAsync(questionGroup);
        return Ok();
    }

    [HttpPost("deleteQuestionGroup/{questionGroupId}")]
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
        if (!TryValidateModel(dto) || dto.Title == null || dto.Context == null)
        {
            return BadRequest();
        }
        panelManager.AddTimeLine(panelId, dto.Title, dto.Context, dto.PostTime, dto.BidningId, dto.BindingName);
        return Created();
    }

    [HttpGet("GetTimeLine/{panelId}")]
    public IActionResult TimeLinePartial(Guid panelId)
    {
        var timeLine = panelManager.GetTimeLineFromPanelId(panelId).GetAwaiter().GetResult();

        return PartialView("_TimeLinePartial", timeLine);
    }

    [HttpGet("GetDocuments/{panelId}")]
    public async Task<IActionResult> DocumentsPartial(Guid panelId)
    {
        var documents = await panelManager.GetDocumentsFromPanel(panelId);

        return PartialView("_DocumentsPartials", documents);
    }

    [HttpGet("GetResults/{panelId}")]
    public async Task<IActionResult> ResultsPartial(Guid panelId)
    {
        var recommendations = await panelManager.GetRecommendationsForPanel(panelId);

        return PartialView("_ResultsPartial", recommendations);
    }

    [HttpGet("GetAnnouncements/{panelId}")]
    public IActionResult AnnouncementsPartial(Guid panelId)
    {
        var announcements = organizationManager.GetAnnouncementsFromPanel(panelId).GetAwaiter().GetResult();

        return PartialView("_AnnouncementsPartial", announcements);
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
    [Authorize(Roles = "Organisatie")]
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
            if (string.IsNullOrEmpty(questionOption.QuestionText) || questionOption.OptionIds == null ||
                !questionOption.OptionIds.Any()) return BadRequest("Invalid question or options provided.");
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
    [Authorize(Roles = "Organisatie")]
    public async Task<ActionResult<Guid>> AddExtraQuestions(Guid recruitmentId, [FromBody] QuestionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var result = await ValidateTenant(recruitmentId);
        if (result != null) return result;

        var extraQuestions = await questionManager.GetExtraQuestionFromRecruitmentId(recruitmentId);

        if (extraQuestions is null) return NotFound();

        await questionGroupManager.ChangeAsync(extraQuestions);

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

    [HttpPost("UpdateGemeenteEnSizeOfRecruitment")]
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

        var recruitment = recruitmentManager.GetRecruitmentWithPanel(dto.RecruitmentId);
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment * 10;
        recruitment.Gemeente = dto.Gemeente;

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

        var questionGroups = questiongroups as QuestionGroup[] ?? questiongroups.ToArray();
        foreach (var questionGroup in questionGroups)
        {
            var amountForThatgroup = recruitmentSize.SizeOfRecruitment * (questionGroup.Percentage / 100.0) / 10;
            var amountParticipating = questionGroup.Codes.Count(c => c.Participating);
            if (amountParticipating < amountForThatgroup)
                questionGroupIds.Add(questionGroup.QuestionGroupId.ToString());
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
                await userManager.UpdateAsync(user);
                await panelManager.AddUserToPanelAsync(false, user, recruitment.Panel);
            }
        }

        recruitment.IsFinished = true;
        await recruitmentManager.ChangeAsync(recruitment);
        panelManager.SendMailsTooPanelParticipantsAsync(recruitment.Panel,
            "Bevestiging deelname aan het burgerpanel",
            "Geachte [Naam],\n\nMet plezier informeren wij u dat u bent geselecteerd om deel te nemen aan ons burgerpanel. Wij heten u van harte welkom en danken u voor uw bereidheid om bij te dragen aan een representatieve en betrokken samenleving.\n\nAls panellid krijgt u de kans om uw mening te geven over uiteenlopende maatschappelijke thema’s. Uw deelname helpt ons beleid en besluitvorming beter af te stemmen op de wensen en behoeften van inwoners zoals uzelf.\n\nOp uw persoonlijke dashboard vindt u meer informatie over het burgerpanel en de eerstvolgende stappen:\n[userManager.GetUrlForView(\"PanelLid/Dashboard\")]\n\nWij kijken uit naar uw betrokken inbreng en danken u nogmaals voor uw deelname.\n\nMet vriendelijke groet,\nHet Burgerpanelteam\n[Naam organisatie]");
        return Ok();
    }

    [HttpPost("ForceFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> ForceFinalLoting(Guid recruitmentId)
    {
        var questiongroups = await questionManager.GetQuestionGroupsByRecruitmentId(recruitmentId);
        var currentSizeOfrecruitmentSize = await recruitmentManager.GetCurrentSizeOfRecruitmentAsync(recruitmentId);

        foreach (var codes in questiongroups)
        {
            var amountForThatgroup = currentSizeOfrecruitmentSize * (codes.Percentage / 100.0);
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
                var recruitments = await recruitmentManager.GetPanelFromRecruitmentId(recruitmentId);
                if (recruitments == null || recruitments.Panel == null)
                    return BadRequest();

                await panelManager.AddUserToPanelAsync(false, user, recruitments.Panel);
            }
        }

        var recruitment = await recruitmentManager.GetByIdAsync(recruitmentId);
        if (recruitment == null)
            return BadRequest();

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

    [HttpGet("GetEnqueteQuestionStats/{EnqueteId}")]
    public async Task<IActionResult> GetEnqueteQuestionStats(Guid enqueteId)
    {
        var enquete = await panelManager.GetEnqueteById(enqueteId);

        var questionStats = new List<QuestionStatsDto>();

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