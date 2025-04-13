using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class OrganizationsController : Controller
{
    private readonly ICodeManager _codeManager;
    private readonly IManager<Option> _optionManager;
    private readonly IQuestionManager _questionManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IManager<QuestionGroup> _questionGroupManager;
    private readonly IPanelManager _panelManager;
    private readonly UserManager _userManager;
    private readonly IOrganizationManager _organizationManager;

    public OrganizationsController(IRecruitmentManager recruitmentManager, 
        IManager<Option> optionManager, IManager<QuestionGroup> questionGroupManager,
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

    #region Rekruting
    
    [HttpGet("DefaultQuestion")]
    public ActionResult<QuestionDto> GetDefaultQuestion()
    {
        var defaultQuestion = _questionManager.GetDefaultQuestions();
        return Ok(defaultQuestion.Questions.Select(dq => new QuestionDto()
        {
            QuestionId = dq.QuestionId,
            QuestionText = dq.QuestionText,
            OptionIds = dq.Options.Select(o => new OptionsInfo()
            {
                OptionIds = o.OptionId.ToString(),
                text = o.OptionText
            }).ToList()
        }));
    }

    [HttpPost("AddQuestionGroup/{RecruitmentId}")]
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

    [HttpPost("AddExtraQuestions/{RecruitmentId}")]
    public async Task<ActionResult<Question>> AddExtraQuestions(List<ExtraQuestionDto> dto, string RecruitmentId)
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

        if (!Guid.TryParse(RecruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }

        extraQuestion.RecruitmentId = recruitmentGuid;
        await _questionGroupManager.AddAsync(extraQuestion);

        return Created();
    }

    [HttpPost("finishRekruitment/{RecruitmentId}")]
    public async Task<ActionResult<Question>> FinishRekruitment(RekrutingDto dto, string recruitmentId)
    {
        if (!ModelState.IsValid)
            return BadRequest();
        
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }

        var recruitment = _recruitmentManager.GetRecruitmentWithPanel(recruitmentGuid);
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment*10;
        recruitment.Gemeente = dto.Gemeente;

        foreach (var defaultQuestion in recruitment.DefaultQuestions)
        {
            if (defaultQuestion.isLotingGroup)
            {
                var amount = recruitment.SizeOfRecruitment * (defaultQuestion.Percentage / 100.0);
                int? finalAmount = (int)Math.Round(amount);
                var code = _recruitmentManager.GenerateCodes(finalAmount, defaultQuestion);
                foreach (var code1 in code)
                {
                    await _codeManager.AddAsync(code1);
                }
            }
        }
        
        await _recruitmentManager.ChangeAsync(recruitment);
        foreach (var questionGroup in _questionManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid))
        {
            var question = _questionManager.GetUsedQuestionsOfQuestionGroup(questionGroup.QuestionGroupId);
            var held = "ee";
        }
        return Ok();
    }
    #endregion

    #region Codes
    [HttpGet("GetCodes/{RecruitmentId}")]
    public async Task<ActionResult> GetCodes(string RecruitmentId)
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
    
    #region FinalLoting
    [HttpGet("GetQuestionGroups/{recruitmentId}")]
    public async Task<IActionResult> GetQuestionGroups(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Ongeldige RecruitmentId.");
        }
        
        var questiongroups = _questionManager.GetQuestionGroupsByRecruitmentId(recruitmentGuid);
        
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
            var amountForThatgroup = (recruitmentSize.SizeOfRecruitment * (questionGroup.Percentage / 100.0))/10;
            var amountParticipating = questionGroup.Codes.Where(c => c.Participating).Count();
            if (amountParticipating < amountForThatgroup)
                questionGroupIds.Add(questionGroup.QuestionGroupId.ToString());
        }

        if (!questionGroupIds.IsNullOrEmpty())
            return BadRequest(questionGroupIds);
        
        foreach (var codes in questiongroups)
        {
            var amountForThatgroup = (recruitmentSize.SizeOfRecruitment * (codes.Percentage / 100.0))/10;
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(x => Guid.NewGuid()).Take((int)amountForThatgroup).ToList();

            foreach (var code in randomItems)
            {
                var user = await _userManager.GetUserByCode(code);
                var result = await _userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panel = _recruitmentManager.GetPanelFromRecruitmentId(recruitmentGuid);
                var PanelParticipant = new PanelParticipant(false,user,panel.Panel);
                var panels = _panelManager.AddUserToPanel(PanelParticipant,panel.Panel);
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
            var randomItems = codes.Codes.Where(c => c.Participating).OrderBy(x => Guid.NewGuid()).Take((int)amountForThatgroup).ToList();

            foreach (var code in randomItems)
            {
                var user = await _userManager.GetUserByCode(code);
                var result = await _userManager.AddToRoleAsync(user,
                    "PanelLid");
                if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
                var panel = _recruitmentManager.GetPanelFromRecruitmentId(recruitmentGuid);
                var panelParticipant = new PanelParticipant(false,user,panel.Panel);
                var panels = _panelManager.AddUserToPanel(panelParticipant,panel.Panel);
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


    
}