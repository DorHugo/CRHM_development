using BurgerPanelBL;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Controllers;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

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