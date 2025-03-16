using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Views.Rekruting;

public class RekrutingController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IRecruitmentManager _recruitmentManager;

    public RekrutingController(ILogger<HomeController> logger,
        IRecruitmentManager recruitmentManager)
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
    public async Task<IActionResult> DeelgroepAanmaken(List<Guid> SelectedOptions)
    {
        var questions = SelectedOptions;
        return Redirect("/Rekruting");
    }
}