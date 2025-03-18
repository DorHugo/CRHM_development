

using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;
[ApiController]
[Route("api/Rekrutings")]
public class RekrutingsController : Controller
{

    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly IUsedQuestionManager _usedQuestionManager;
    private readonly IManager<Option> _optionManager;
   

    public RekrutingsController(IRecruitmentManager recruitmentManager, IQuestionGroupManager questionGroupManager, IUsedQuestionManager usedQuestionManager, IManager<Option> optionManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
        _usedQuestionManager = usedQuestionManager;
        _optionManager = optionManager;
    }

    [HttpPost("newQuestion")]
    public ActionResult<Question> newQuestion(List<QuestionDto>? questions)
    {
        if (questions == null)
        {
            return BadRequest();
        }
        return Ok();
    }

    [HttpGet("DefaultQuestion")]
    public async Task<ActionResult<Question>> GetDefaultQuestion()
    {
         var defaultQuestion = _recruitmentManager.GetDefaultQuestionGroups();
        return Ok(defaultQuestion.Questions.Select(dq => new QuestionDto
        {
            QuestionId = dq.QuestionId.ToString(),
            QuestionText = dq.QuestionText,
            OptionIds = dq.Options.Select(o => new OptionsInfo
            {
                OptionIds = o.OptionId.ToString(),
                text = o.OptionText
            }).ToList()
        }));
    }
    
    [HttpPost("AddQuestionGroup")]
    public async Task<IActionResult> AddQuestionGroup(QuestionGroupDto dto)
    {
        if (string.IsNullOrEmpty(dto.Name)) return BadRequest("hugo");
        
        var newQuestionGroup = new QuestionGroup
        {
            Name = dto.Name,
            Percentage = dto.Percentage
        };
        foreach (var question in dto.Questions)
        {
            var newUsedQuestion = new UsedQuestion
            {
                QuestionGroup = newQuestionGroup
            };
            
            foreach (var option in dto.Options)
            {
                var newUsedOption = new UsedOption
                {
                    OptionId = option.OptionId
                };
                var optionObject =  await _optionManager.GetByIdAsync(option.OptionId);
                _usedQuestionManager.AddChosenOptionToUsedQuestion(optionObject , newUsedOption);
            }
            _usedQuestionManager.AddQuestionGroupToUsedQuestion(newUsedQuestion, newQuestionGroup);
        }
        await _questionGroupManager.AddAsync(newQuestionGroup);
        return CreatedAtAction(nameof(AddQuestionGroup), new { id = newQuestionGroup.QuestionGroupId }, newQuestionGroup);
    }

}