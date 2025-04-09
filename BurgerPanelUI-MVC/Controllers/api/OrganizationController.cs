using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("api/[controller]")]
public class OrganizationController : Controller
{
    private readonly ICodeManager _codeManager;
    private readonly IManager<Option> _optionManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly IManager<QuestionGroup> _questionGroupManager;
    private readonly IQuestionManager _questionManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly ICodeManager _codeManager;
    private readonly IPanelManager _panelManager;
    private readonly IFacilitationManager _facilitationManager;
    

    public OrganizationController(IRecruitmentManager recruitmentManager, IManager<Option> optionManager, IManager<QuestionGroup> questionGroupManager, IQuestionManager questionManager, ICodeManager codeManager, IOrganizationManager organizationManager, IPanelManager panelManager, IFacilitationManager facilitationManager)
    {
        _recruitmentManager = recruitmentManager;
        _optionManager = optionManager;
        _questionGroupManager = questionGroupManager;
        _questionManager = questionManager;
        _codeManager = codeManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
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
            PanelId = panelId,
            FileType = fileType,
            CreatedAt = dto.CreatedAt,
            Visibility = dto.Visibility,
            Panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult()
        };

        _organizationManager.AddDocumentToPanel(document, document.Panel);
        return CreatedAtAction(nameof(AddDocument), new { id = document.DocumentId }, document);
    }

    [HttpDelete("DeleteDocument/{id}")]
    public async Task<IActionResult> DeleteDocument(Guid id)
    {
        _organizationManager.DeleteDocumentById(id);
        return NoContent();
    }

    #region QuestionGroupLogic

    //TODO : ALL DE IMPLEMTATIE VOOR HET INLADEN ENZO VAN VRAGEN

    [HttpGet("GetQuestionGroups/{recruitmentId}")]
    public async Task<IActionResult> GetQuestionGroups(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }

        var questiongroups = _recruitmentManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);

        return Ok(questiongroups.Select(q => new LotingDto()
        {
            LotingId = q.QuestionGroupId.ToString(),
            Name = q.Name
        }));
    }

    [HttpGet("GetAllUsedQuestions/{recruitmentId}")]
    public async Task<IActionResult> GetAllUsedQuestions(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }

        return Ok();
    }


    [HttpGet("DefaultQuestion")]
    public async Task<ActionResult<IEnumerable<QuestionDto>>> GetDefaultQuestion()
    {
        var defaultQuestion = _recruitmentManager.GetDefaultQuestionGroups();

        var result = defaultQuestion.Questions.Select(dq => new QuestionDto
        {
            QuestionId = dq.QuestionId,
            QuestionText = dq.QuestionText,
            OptionIds = dq.Options.Select(o => new OptionsInfo
            {
                OptionIds = o.OptionId.ToString(),
                text = o.OptionText
            }).ToList()
        });

        return Ok(result);
    }


    [HttpPost("AddQuestionGroup/{recruitmentId}")]
    public async Task<IActionResult> AddQuestionGroup([FromBody] QuestionGroupDto dto, string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }

        var newQuestionGroup = new QuestionGroup
        {
            Name = dto.Name,
            Percentage = dto.Percentage,
            isLotingGroup = true,
            RecruitmentId = recruitmentGuid,
            isExtraQuestions = false
        };
        foreach (var newUsedQuestion in dto.Questions.Select(_ => new UsedQuestion
                 {
                     QuestionGroupId = newQuestionGroup.QuestionGroupId,
                 }))
        {
            foreach (var option in dto.Options)
            {
                var newUsedOption = new UsedOption
                {
                    OptionId = option.OptionId
                };
                var optionObject = await _optionManager.GetByIdAsync(option.OptionId);
                _questionManager.AddChosenOptionToUsedOption(optionObject, newUsedOption);
            }

            _questionManager.AddQuestionGroupToUsedQuestion(newUsedQuestion, newQuestionGroup);
        }

        return CreatedAtAction(nameof(AddQuestionGroup), new { id = newQuestionGroup.QuestionGroupId },
            newQuestionGroup);
    }

    [HttpPost("AddExtraQuestions/{recruitmentId}")]
    public async Task<ActionResult<Question>> AddExtraQuestions(List<ExtraQuestionDto> dto, string recruitmentId)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var extraQuestion = new QuestionGroup()
        {
            Name = "ExtraQuestions",
            isLotingGroup = false,
            isExtraQuestions = true
        };
        foreach (var questionDto in dto)
        {
            var question = new Question()
            {
                QuestionText = questionDto.Text,
            };
            foreach (var optionsDto in questionDto.Options)
            {
                var option = new Option()
                {
                    OptionText = optionsDto.Text
                };
                question.Options.Add(option);
            }

            await _questionManager.AddAsync(question);
            extraQuestion.Questions.Add(question);
        }

        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }

        extraQuestion.RecruitmentId = recruitmentGuid;
        await _questionGroupManager.AddAsync(extraQuestion)!;

        return Created();
    }

    #endregion

    #region RecruitmentLogic

    [HttpPost("finishRekruitment/{RecruitmentId}")]
    public async Task<ActionResult<Question>> finishRekruitment(RekrutingDto dto, string RecruitmentId)
    {
        if (!ModelState.IsValid)
            return BadRequest();
        if (!Guid.TryParse(RecruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }

        var recruitment = _recruitmentManager.GetRecruitmentWithPanel(recruitmentGuid);
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment;
        recruitment.Gemeente = dto.Gemeente;

        foreach (var VARIABLE in recruitment.DefaultQuestions)
        {
            if (VARIABLE.isLotingGroup)
            {
                var amount = recruitment.SizeOfRecruitment * (VARIABLE.Percentage / 100.0);
                int? finalAmount = (int)Math.Round(amount);
                var code = _recruitmentManager.GenerateCodes(finalAmount, VARIABLE);
                foreach (var code1 in code)
                {
                    await _codeManager.AddAsync(code1);
                }
            }
        }

        //TODO : EEN VIEW TOEVOEGEN ZODAT JE EEN TABEL KRIJGT MET AL DE CODES OM HET GEMAKKLIJKER TE MAKEN


        await _recruitmentManager.ChangeAsync(recruitment);

        var redirectUrl = Url.Action("Codes", "Rekruting", new { code = recruitment.RecruitmentId }, Request.Scheme);
        return Ok(new { redirectUrl = redirectUrl });
    }

    [HttpGet("GetCodes/{RecruitmentId}")]
    public async Task<ActionResult> finishRekruitment(string RecruitmentId)
    {
        var code = _questionManager.GetAllQuestionGroupsWithCodes(RecruitmentId);
        List<string> codes = new List<string>();
        foreach (var code1 in code)
        {
            codes.Add(code1.Value);
        }

        return Ok(codes);
    }

    #endregion

    [HttpPost("AddDocument/{panelId}")]
    public async Task<IActionResult> AddDocument(Guid panelId, DocumentDto dto)
    {
        if (dto.PdfFile.Length == 0)
            return BadRequest("PDF-bestand ontbreekt of is leeg.");

        using var memoryStream = new MemoryStream();
        await dto.PdfFile.CopyToAsync(memoryStream);

        var document = new Document
        {
            DocumentId = Guid.NewGuid(),
            Title = dto.Title,
            PdfData = memoryStream.ToArray(),
            PanelId = panelId,
            CreatedAt = dto.CreatedAt,
            Visibility = dto.Visibility,
            Panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult()
        };

        _organizationManager.AddDocumentToPanel(document,document.Panel);
        return CreatedAtAction(nameof(AddDocument), new { id = document.DocumentId }, document);
    }
    
    [HttpDelete("DeleteDocument/{id}")]
    public async Task<IActionResult> DeleteDocument(Guid id)
    {
        _organizationManager.DeleteDocumentById(id);
        return NoContent(); 
    }
    
    [HttpGet("Dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var totalAdviezen = _organizationManager.GetAllDocuments().Count();
        var actievePanels = await _panelManager.GetAllAsync().CountAsync();
        var laatsteFacilitation = await _facilitationManager.GetAllAsync().LastAsync();

        var model = new DashboardViewModel
        {
            AantalAdviezen = totalAdviezen,
            ActievePanels = actievePanels,
            LaatsteFacilitation = laatsteFacilitation,
        };
        return View(model);
    }
    
}