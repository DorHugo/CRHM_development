using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;
[ApiController]
[Route("api/Rekrutings")]
public class RekrutingsController : Controller
{

    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionManager _questionManager;
   

    public RekrutingsController(IRecruitmentManager recruitmentManager, IQuestionManager questionManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionManager = questionManager;
    }

    


    [HttpGet("DefaultQuestion")]
    public async Task<ActionResult<Question>> GetDefaultQuestion()
    {
         var defaultQuestion = _recruitmentManager.GetDefaultQuestionGroups();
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
    
    [HttpPost("AddQuestionGroup/{recruitmentId}")]
    public async Task<IActionResult> AddQuestionGroup([FromBody] QuestionGroupDto dto, string recruitmentId)
    {
        var newQuestionGroup = new QuestionGroup
        {
            Name = dto.Name,
            Percentage = dto.Percentage
        };

        foreach (var question in dto.Questions)
        {
            var newUsedQuestion = new UsedQuestion
            {
                QuestionGroupId = newQuestionGroup.QuestionGroupId,
                UsedQuestionId = question.QuestionId
            };
            
            var selectedOption = question.OptionId;
            {
                var newUsedOption = new UsedOption
                {
                    OptionId = selectedOption,
                    UsedQuestionId = newUsedQuestion.UsedQuestionId
                };
                var newOption = new Option
                {
                    OptionId = selectedOption,
                    OptionText = question.OptionIds.First().text
                };

                _questionManager.AddChosenOptionToUsedOption(newOption, newUsedOption);
            }
            _questionManager.AddQuestionGroupToUsedQuestion(newUsedQuestion, newQuestionGroup);
        }

        return CreatedAtAction(nameof(AddQuestionGroup), new { id = newQuestionGroup.QuestionGroupId }, newQuestionGroup);
    }

    
    [HttpPost("AddExtraQuestions/{recruitmentId}")]
    public async Task<ActionResult<Question>> AddExtraQuestions(List<ExtraQuestionDto> dto,string recruitmentId)
    {
        if(!ModelState.IsValid)
            return BadRequest();
        
        var extraQuestion = new QuestionGroup()
        {
            Name = "ExtraQuestions"
        };
        foreach (var questionDto in dto)
        {
            var question = new Question()
            {
                QuestionText = questionDto.Text,
            };
            foreach (var option in questionDto.Options.Select(optionsDto => new Option()
                     {
                         OptionText = optionsDto.Text
                     }))
            {
                question.Options.Add(option);
            }
            await _questionManager.AddAsync(question);
            extraQuestion.Questions.Add(question);
        }
        if (!Guid.TryParse(recruitmentId, out var recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }
        extraQuestion.RecruitmentId = recruitmentGuid;
        await _questionManager.AddAsync(extraQuestion)!;
        
        return Created();
    }
    
    [HttpPost("finishRekruitment/{recruitmentId}")]
    public async Task<ActionResult<Question>> FinishRekruitment(RekrutingDto dto,string recruitmentId)
    {
        if(!ModelState.IsValid)
            return BadRequest();
        if (!Guid.TryParse(recruitmentId, out Guid recruitmentGuid))
        {
            return BadRequest("Invalid GUID format.");
        }
        var recruitment = _recruitmentManager.GetRecruitmentWithPanel(recruitmentGuid);
        if (recruitment == null) return BadRequest();
        recruitment.SizeOfRecruitment = dto.SizeOfRecruitment;
        recruitment.Gemeente = dto.Gemeente;
        await _recruitmentManager.ChangeAsync(recruitment);
        return Ok();
    }
}