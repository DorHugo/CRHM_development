

using BurgerPanelBL;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Controllers.api;
[ApiController]
[Route("api/Rekrutings")]
public class RekrutingsController : Controller
{

    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly IQuestionManager _questionManager;
   

    public RekrutingsController(IRecruitmentManager recruitmentManager, IQuestionGroupManager questionGroupManager, IQuestionManager questionManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
        _questionManager = questionManager;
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
    
    [HttpPost("AddQuestionGroup")]
    public async Task<IActionResult> AddQuestionGroup(QuestionGroupDto dto)
    {
        if (string.IsNullOrEmpty(dto.Name))return BadRequest("Naam is required");


        List<Question> questionOption = new();
        foreach (var question in dto.Questions)
        {
            var quest = _questionManager.GetQuestionWithId(question.QuestionId);
        }

        var newQuestionGroup = new QuestionGroup
        {
            Name = dto.Name,
            Percentage = dto.Percentage,
            Questions = questionOption
        };
       
        await _questionGroupManager.AddAsync(newQuestionGroup);
        return CreatedAtAction(nameof(AddQuestionGroup), new { id = newQuestionGroup.QuestionGroupId }, newQuestionGroup);
    }
}