using System.Text;
using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class OrganizationsController : Controller
{
    private readonly ICodeManager _codeManager;
    private readonly IOptionManager _optionManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly IQuestionManager _questionManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly UserManager _userManager;

    public OrganizationsController(IRecruitmentManager recruitmentManager,
        IOptionManager optionManager, IQuestionGroupManager questionGroupManager,
        IQuestionManager questionManager, ICodeManager codeManager, IPanelManager panelManager,
        UserManager userManager, IOrganizationManager organizationManager)
    {
        _recruitmentManager = recruitmentManager;
        _optionManager = optionManager;
        _questionGroupManager = questionGroupManager;
        _questionManager = questionManager;
        _codeManager = codeManager;
        _panelManager = panelManager;
        _userManager = userManager;
        _organizationManager = organizationManager;
    }

    private async Task<UnauthorizedResult?> ValidateTenant(Guid recruitmentId)
    {
        var recruitment = _recruitmentManager.GetRecruitmentWithPanel(recruitmentId);
        var user = await _userManager.GetUserAsync(User);
        if (user == null || recruitment.Panel == null)
        {
            return Unauthorized();
        }

        if (recruitment.Panel.TenantId != user.TenantId)
        {
            return Unauthorized();
        }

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

        var document = _organizationManager.AddDocumentToPanel(dto.Title, memoryStream.ToArray(), fileType, panelId,
            dto.CreatedAt, dto.Visibility);
        return CreatedAtAction(nameof(AddDocument), new { id = document.DocumentId }, document);
    }

    [HttpDelete("DeleteDocument/{id}")]
    public Task<IActionResult> DeleteDocument(Guid id)
    {
        _organizationManager.DeleteDocumentById(id);
        return Task.FromResult<IActionResult>(NoContent());
    }

    #region Rekruting

    [HttpPost("AddQuestionGroup")]
    [Authorize(Roles = ("Organisatie"))]
    public async Task<IActionResult> AddQuestionGroup([FromBody] RecruitmentViewModel dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await ValidateTenant(dto.RecruitmentId);
        if (result != null)
        {
            return result;
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        var tenantId = user.TenantId;
        var newQuestionGroupName = dto.QuestionGroupName;
        var newQuestionGroupPercentage = dto.QuestionGroupPercentage;
        var newQuestionGroupRecruitmentId = dto.RecruitmentId;
        var newQuestionGroup = await _questionGroupManager.AddAsync(qg =>
        {
            qg.Name = newQuestionGroupName;
            qg.Percentage = newQuestionGroupPercentage;
            qg.RecruitmentId = newQuestionGroupRecruitmentId;
            qg.isLotingGroup = true;
            qg.isExtraQuestions = false;
            qg.TenantId = tenantId;
        });

        foreach (var questionOption in dto.DefaultQuestions)
        {
            var option = await _optionManager.GetByIdAsync((Guid)questionOption.OptionIds.First().OptionIds);
            var question = await _questionManager.GetByIdAsync((Guid)questionOption.QuestionId);
            var questionGroup = await _questionGroupManager.GetByIdAsync(newQuestionGroup.QuestionGroupId);

            var newUsedQuestion = new UsedQuestion()
            {
                Option = option,
                Question = question,
                QuestionGroup = questionGroup
            };
            await _questionManager.AddNewUsedQuestion(newUsedQuestion);
        }

        return Ok(newQuestionGroup.QuestionGroupId);
    }


    [HttpPost("AddExtraQuestion")]
    [Authorize(Roles = ("Organisatie"))]
    public async Task<ActionResult<Guid>> AddExtraQuestions([FromBody] RecruitmentViewModel dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var result = await ValidateTenant(dto.RecruitmentId);
        if (result != null)
        {
            return result;
        }

        var ExtraQuestions = _questionManager.GetExtraQuestionFromRecruitmentId(dto.RecruitmentId);

        await _questionGroupManager.ChangeAsync(ExtraQuestions);

        var addedQuestion = await _questionManager.AddAsync(q =>
        {
            q.QuestionText = dto.ExtraQuestions.First().QuestionText;
            q.QuestionGroup = ExtraQuestions;

            foreach (var optDto in dto.ExtraQuestions.First().OptionIds)
                q.Options.Add(new Option
                {
                    OptionId = Guid.NewGuid(),
                    OptionText = optDto.Text
                });
        });

        return Ok(addedQuestion.QuestionId);
    }


    [HttpDelete("DeleteExtraQuestion/{questionId}")]
    public async Task<ActionResult> DeleteExtraQuestion(string questionId)
    {
        if (!Guid.TryParse(questionId, out Guid questionGuid))
            return BadRequest("Invalid question ID format");

        var question = await _questionManager.GetByIdAsync(questionGuid);
        var options = _questionManager.GetOptionsByQuestionId(question.QuestionId);
        foreach (var option in options)
        {
            await _optionManager.RemoveAsync(option);
        }

        await _questionManager.RemoveAsync(question);

        return Ok();
    }

    [HttpPost("UpdateGemeenteEnSizeOfRecruitment")]
    public async Task<ActionResult> UpdateGemeenteEnSizeOfRecruitment([FromBody] RecruitmentViewModel dto)
    {
        
        var recruitment = await _recruitmentManager.GetByIdAsync(dto.RecruitmentId);
        recruitment.Gemeente = dto.Gemeente;
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment;
        await _recruitmentManager.ChangeAsync(recruitment);

        return Ok();
    }

    [HttpGet("GetQuestionGroupInformation/{questionGroupId}")]
    public async Task<IActionResult> GetQuestionGroupInformation(Guid questionGroupId)
    {
        var UsedQuestion = _questionManager.GetUsedQuestionsOfQuestionGroup(questionGroupId);
        return Ok(UsedQuestion.Select(b => new RecruitmentViewModel()
        {
            QuestionGroupName = b.QuestionGroup.Name,
            DefaultQuestions = new[]
            {
                new QuestionDto()
                {
                    QuestionText = b.Question.QuestionText,
                    OptionIds = new[]
                    {
                        new OptionsDto()
                        {
                            Text = b.Question.Options.First().OptionText,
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

        var recruitment = _recruitmentManager.GetRecruitmentWithPanel(dto.RecruitmentId);
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment * 10;
        recruitment.Gemeente = dto.Gemeente;

        foreach (var defaultQuestion in recruitment.DefaultQuestions)
            if (defaultQuestion.isLotingGroup)
            {
                var amount = recruitment.SizeOfRecruitment * (defaultQuestion.Percentage / 100.0);
                var succeeded = await _recruitmentManager.GenerateCodes((int)amount, defaultQuestion);
                if (succeeded == false) return BadRequest();
            }
        }

        await _recruitmentManager.ChangeAsync(recruitment);
        return Ok();
    }

    [HttpGet("GetAllQuestionGroups/{recruitmentId}")]
    public async Task<IActionResult> GetAllQuestionGroups(Guid recruitmentId)
    {
        var defaultQuestionGroups = _recruitmentManager.GetQuestionGroupsByRecruitmentId(recruitmentId);
        var extraQuestionsGroup = _recruitmentManager.GetExtraQuestionFromRecruitmentId(recruitmentId);
        return Ok();
    }
     
    #endregion

    #region Codes

    [HttpGet("GetNextOrPreviousTenCodes/{questionGroupId}/{currentPosition}")]
    public async Task<ActionResult> GetNextTenCodes(Guid questionGroupId,int currentPosition)
    {
        var codes = _questionManager.GetNextTenCodesFromQuestionGroupId(questionGroupId, currentPosition);
        return Ok(codes.Select(c => new CodesDto()
        {
            Code = c.Value,
            Used = c.SignedUp
        }));
    }
    
    [HttpGet("DownloadCSVCodes/{questionGroupId}")]
    public FileContentResult DownloadCsvCodes(Guid questionGroupId)
    {
        
        var codes = _codeManager.GetCodesFromQuestionGroup(questionGroupId);
        var usedQuestions = _questionManager.GetUsedQuestionsOfQuestionGroup(questionGroupId);
        var csv = new StringBuilder();
        var questions = "";
        var options = "";
        foreach (var question in usedQuestions)
        {
            questions += "," + question.Question.QuestionText;
            options += "," + question.Option.OptionText;
        }

        csv.AppendLine("Code,Used" + questions);

        foreach (var code in codes)
        {
            csv.AppendLine($"{code.Value},{code.SignedUp}" + options);
        }

        var buffer = Encoding.UTF8.GetBytes(csv.ToString());

        return File(buffer, "text/csv", usedQuestions.First().QuestionGroup.Name + ".csv");
    }

    #endregion

    #region FinalLoting

    [HttpGet("GetQuestionGroups/{recruitmentId}")]
    public async Task<IActionResult> GetQuestionGroups(Guid recruitmentId)
    {
        var questiongroups = _questionManager.GetQuestionGroupsByRecruitmentId(recruitmentId);

        return Ok(questiongroups.Select(q => new LotingDto()
        {
            LotingId = q.QuestionGroupId.ToString(),
            Name = q.Name,
            AantalDeelnemers = q.Codes.Where(c => c.Participating).Count(),
            AantalNietAangemeld = q.Codes.Where(c => !(c.SignedUp)).Count(),
            AantalAfgewezen = q.Codes.Where(c => c.SignedUp && (!c.Participating)).Count(),
        }));
    }

    [HttpPost("startFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> StartFinalLoting(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }

        List<string> questionGroupIds = new List<string>();

        var questiongroups = _questionManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
        var recruitmentSize = await _recruitmentManager.GetByIdAsync(recruitmentGuid);

        foreach (var questionGroup in questiongroups)
        {
            var amountForThatgroup = (recruitmentSize.SizeOfRecruitment * (questionGroup.Percentage / 100.0)) / 10;
            var amountParticipating = questionGroup.Codes.Where(c => c.Participating).Count();
            if (amountParticipating < amountForThatgroup)
                questionGroupIds.Add(questionGroup.QuestionGroupId.ToString());
        }
        
        //TODO wanneer finale oplevering dit uitcommenten
        /*if (!questionGroupIds.IsNullOrEmpty())
            return BadRequest(questionGroupIds);*/

        foreach (var codes in questiongroups)
        {
            var amountForThatgroup = (recruitmentSize.SizeOfRecruitment * (codes.Percentage / 100.0)) / 10;
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(x => Guid.NewGuid())
                .Take((int)amountForThatgroup).ToList();

            foreach (var code in randomItems)
            {
                var user = await _userManager.GetUserByCode(code);
                var result = await _userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panelLidRole = await _userManager.GetRoleByNameAsync("PanelLid");
                user.Roles = panelLidRole;
                await _userManager.UpdateAsync(user);
                var panel = _recruitmentManager.GetPanelFromRecruitmentId(recruitmentGuid);
                var PanelParticipant = new PanelParticipant(false, user, panel.Panel);
                var panels = _panelManager.AddUserToPanel(PanelParticipant, panel.Panel);
            }
        }


        return Ok();
    }

    [HttpPost("ForceFinalLoting/{recruitmentId}")]
    public async Task<IActionResult> ForceFinalLoting(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }


        var questiongroups = _questionManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
        var currentSizeOfrecruitmentSize = await _recruitmentManager.GetCurrentSizeOfRecruitment(recruitmentGuid);

        foreach (var codes in questiongroups)
        {
            var amountForThatgroup = (currentSizeOfrecruitmentSize * (codes.Percentage / 100.0));
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(x => Guid.NewGuid())
                .Take((int)amountForThatgroup).ToList();

            foreach (var code in randomItems)
            {
                var user = await _userManager.GetUserByCode(code);
                var result = await _userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panel = _recruitmentManager.GetPanelFromRecruitmentId(recruitmentGuid);
                var panelParticipant = new PanelParticipant(false, user, panel.Panel);
                var panels = _panelManager.AddUserToPanel(panelParticipant, panel.Panel);
            }
        }

        return Ok();
    }

    #endregion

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

        var document = new Document
        {
            DocumentId = Guid.NewGuid(),
            Title = dto.Title,
            Data = memoryStream.ToArray(),
            FileType = fileType,
            PanelId = panelId,
            CreatedAt = dto.CreatedAt,
            Visibility = dto.Visibility,
            Panel = await _panelManager.GetByIdAsync(panelId)
        };

        _organizationManager.AddDocumentToPanel(document, document.Panel);
        var panel = await _panelManager.GetByIdAsync(panelId);
        if(document.Visibility is Visibility.PanelLeden or Visibility.Publiek)
            _panelManager.SendMailsTooPanelParticipants(
                panel,
                "Nieuwe verslag is upgeload voor BurgerPanel "+panel.Topic,
                $"Er is een nieuwe verslag upgeload, ga naar de project pagina {_userManager.GetUrlForView("PanelLid/ProjectPagina")}" +
                $"of ga naar verslag pagina {_userManager.GetUrlForView("PanelLid/ProjectPagina/Verslag")}");
        return CreatedAtAction(nameof(AddDocument), new { id = document.DocumentId }, document);
    }

    [HttpDelete("DeleteDocument/{id}")]
    public async Task<IActionResult> DeleteDocument(Guid id)
    {
        _organizationManager.DeleteDocumentById(id);
        return NoContent();
    }

    [HttpPost("AddQuestion/{questionGroupId}")]
    public async Task<IActionResult> AddQuestion(Guid questionGroupId, [FromBody] QuestionDto dto)
    {
        var newQuestion = await _questionManager.AddAsync(q =>
        {
            q.QuestionGroupId = questionGroupId;
            q.QuestionText = dto.QuestionText;
            q.Options = dto.OptionIds.Select(o => new Option { OptionText = o.Text }).ToList();
        });

        return Ok(newQuestion.QuestionId);
    }

    #region Enquete

    [HttpPost("AddEnqueteQuestion/{EnqueteId}")]
    public async Task<ActionResult<Guid>> AddEnqueteQuestion(Guid EnqueteId,[FromBody] QuestionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var enquete = _panelManager.GetEnqueteById(EnqueteId);
        var question = await _questionManager.AddAsync(q =>
        {
            q.QuestionText    = dto.QuestionText;
            q.Options         = dto.OptionIds.Select(o => new Option
            {
                OptionText = o.Text
            }).ToList();
            q.Enquete = enquete;
        });

        return Ok(question.QuestionId);
    }

    [HttpDelete("DeleteEnqueteQuestion/{QuestionId}")]
    public async Task<ActionResult<Guid>> DeleteEnqueteQuestion(Guid QuestionId)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var question = await _questionManager.GetByIdAsync(QuestionId);
        var option = _questionManager.GetOptionsByQuestionId(QuestionId);
        foreach (var option1 in option)
        {
            await _optionManager.RemoveAsync(option1);
        }

        await _questionManager.RemoveAsync(question);
        return Ok();
    }

    [HttpGet("GetEnqueteQuestionStats/{EnqueteId}")]
    public async Task<IActionResult> GetEnqueteQuestionStats(Guid enqueteId)
    {
        var enquete = _panelManager.GetEnqueteById(enqueteId);

        List<QuestionStatsDto> questionStats = new List<QuestionStatsDto>();

        enquete?.Questions.ForEach(q =>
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
                    AmountChosen = _questionManager.GetAmountOptionChosenInEnqueteFromOptionId(o.OptionId)
                };
                questionStat.Options.Add(option);
                questionStat.TotalAnswers += option.AmountChosen;
            }

            questionStats.Add(questionStat);
        });

        return Ok(questionStats);
    }

    #endregion

    

    [HttpPost("UpdateProjectPagine")]
    public async Task<IActionResult> UpdateProjectPagine([FromBody]ProjectPaginaDto projectPagina)
    {
        var document = _panelManager.GetProjectPaginaDocumentFromPanelId(projectPagina.PanelId);
        document.Data = Encoding.UTF8.GetBytes($"{projectPagina.Title}\n{projectPagina.Description}");
        _organizationManager.ChangeDocument(document);

        return Ok();
    }
    #endregion
}