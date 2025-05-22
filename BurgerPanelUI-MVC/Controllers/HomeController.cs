using System.Diagnostics;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelDomain.Organization;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly UserManager _userManager;

    public HomeController(UserManager userManager)
    private readonly IOrganizationManager _organizationManager;
    private readonly IQuestionManager _questionManager;
    private readonly IOptionManager _optionManager;
    private readonly IProvincieInCijfersApiClient _provincieInCijfersApiClient;
    public HomeController(IOrganizationManager organizationManager, IQuestionManager questionManager, IOptionManager optionManager, IProvincieInCijfersApiClient provincieInCijfersApiClient)
    {
        _organizationManager = organizationManager;
        _questionManager = questionManager;
        _optionManager = optionManager;
        _provincieInCijfersApiClient = provincieInCijfersApiClient;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    
}