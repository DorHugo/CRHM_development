using BurgerPanelBL.ManagerInterfaces;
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
    public IActionResult EnqueteAnswers([FromBody] List<QuestionDto> dto)
    {
        dto.ForEach(async void (q) =>
        {
            await _questionManager.AddNewUsedQuestionAsync(
                null, _questionManager.GetByIdAsync((Guid)q.QuestionId!).GetAwaiter().GetResult(),
                _optionManager.GetByIdAsync((Guid)q.OptionIds!.First().OptionIds!).GetAwaiter().GetResult(), null
            );
        });
        return Ok();
    }
}