

using BurgerPanelBL;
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
   

    public RekrutingsController(IRecruitmentManager _recruitmentManager)
    {
        this._recruitmentManager = _recruitmentManager;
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
        var DefaultQuestion = _recruitmentManager.GetDefaultQuestionGroups();
        return Ok(DefaultQuestion.Questions.Select(Dq => new QuestionDto()
        {
            QuestionId = Dq.QuestionId.ToString(),
            QuestionText = Dq.QuestionText,
            OptionIds = Dq.Options.Select(o => new OptionsInfo()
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

        /* TO DO: var listOfQuestions = _recruitmentManager.GetQuestionWithSelectedOptions(dto.Questions); */
        
        var questionGroup = new QuestionGroup
        {
            Name = dto.Name,
            Percentage = dto.Percentage,
        };
        
        

        return CreatedAtAction(nameof(AddQuestionGroup), new { id = questionGroup.QuestionGroupId }, questionGroup);
    }

}