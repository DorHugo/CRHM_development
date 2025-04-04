using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class OrganizationController : Controller
{
    private readonly ICodeManager _codeManager;
    private readonly IManager<Option> _optionManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly IQuestionManager _questionManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IUsedQuestionManager _usedQuestionManager;

    private readonly IManager<Option> _optionManager;
    private readonly IManager<QuestionGroup> _questionGroupManager;
    private readonly IQuestionManager _questionManager;
    private readonly ICodeManager _codeManager;
    

    public OrganizationController(IRecruitmentManager recruitmentManager, IManager<Option> optionManager, IManager<QuestionGroup> questionGroupManager, IQuestionManager questionManager, ICodeManager codeManager)
    {
        _recruitmentManager = recruitmentManager;
        _optionManager = optionManager;
        _questionGroupManager = questionGroupManager;
        _questionManager = questionManager;
        _codeManager = codeManager;
    }
    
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
    public async Task<ActionResult<Question>> GetDefaultQuestion()
    {
        var defaultQuestion = _recruitmentManager.GetDefaultQuestionGroups();//TODO : dit met recruitmentid verandere van de ingelogde user
        return Ok(defaultQuestion.Questions.Select(dq => new QuestionDto()
        {
            QuestionId = dq.QuestionId.ToString(),
            QuestionText = dq.QuestionText,
            OptionIds = dq.Options.Select(o => new OptionsInfo()
            {
                OptionIds = o.OptionId.ToString(),
                text = o.OptionText
            }).ToList()
        }));
    }

    [HttpPost("AddQuestionGroup/{RecruitmentId}")]
    public async Task<IActionResult> AddQuestionGroup([FromBody] QuestionGroupDto dto, string RecruitmentId)
    {
        if (!Guid.TryParse(RecruitmentId, out Guid recruitmentGuid))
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
                _usedQuestionManager.AddChosenOptionToUsedQuestion(optionObject, newUsedOption);
            }

            _usedQuestionManager.AddQuestionGroupToUsedQuestion(newUsedQuestion, newQuestionGroup);
        }

        return CreatedAtAction(nameof(AddQuestionGroup), new { id = newQuestionGroup.QuestionGroupId },
            newQuestionGroup);
    }

    [HttpPost("AddExtraQuestions/{RecruitmentId}")]
    public async Task<ActionResult<Question>> AddExtraQuestions(List<ExtraQuestionDto> dto, string RecruitmentId)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var ExtraQuestion = new QuestionGroup()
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
            ExtraQuestion.Questions.Add(question);
        }

        if (!Guid.TryParse(RecruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }

        ExtraQuestion.RecruitmentId = recruitmentGuid;
        await _questionGroupManager.AddAsync(ExtraQuestion);

        return Created();
    }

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
        
        foreach (var questionGroup in recruitment.DefaultQuestions)
        {
            if (questionGroup.isLotingGroup)
            {
                var amount = recruitment.SizeOfRecruitment * (questionGroup.Percentage / 100.0);
                var finalAmount = (int)Math.Round(amount, MidpointRounding.AwayFromZero);

                var codes = _recruitmentManager.GenerateCodes(finalAmount, questionGroup).ToList();

                await _codeManager.AddBatchAsync(codes);
            }
        }
        
        await _recruitmentManager.ChangeAsync(recruitment);

        return Ok();
    }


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
    
}