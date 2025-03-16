using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
public class RecruitmentController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IRecruitmentManager _recruitmentManager;

    public RecruitmentController(ILogger<HomeController> logger, IRecruitmentManager recruitmentManager)
    {
        _logger = logger;
        _recruitmentManager = recruitmentManager;
    }

    [HttpGet("/Rekruting")]
    [AllowAnonymous]
    public IActionResult Rekruting()
    {
        var DefaultQuestions = _recruitmentManager.GetDefaultQuestionGroups();
        return View(DefaultQuestions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public IActionResult DeelgroepAanmaken(List<Guid> SelectedOptions)
    {
        var questions = SelectedOptions;
        return Redirect("/Rekruting");
    }
}