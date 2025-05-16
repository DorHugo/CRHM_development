using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class PanelLidsController : Controller
{
    private readonly IOptionManager _optionManager;
    private readonly IQuestionManager _questionManager;

    public PanelLidsController(IQuestionManager questionManager, IOptionManager optionManager)
    {
        _questionManager = questionManager;
        _optionManager = optionManager;
    }

    [HttpPost("EnqueteAnswers")]
    public async Task<IActionResult> EnqueteAnswers([FromBody] List<QuestionDto> dto)
    {
        dto.ForEach(q =>
        {
            _questionManager.AddNewUsedQuestionAsync(new UsedQuestion
            {
                Question = _questionManager.GetByIdAsync((Guid)q.QuestionId).GetAwaiter().GetResult(),
                Option = _optionManager.GetByIdAsync((Guid)q.OptionIds.First().OptionIds).GetAwaiter().GetResult(),
                QuestionGroup = null,
                User = null
            });
        });
        return Ok();
    }
}