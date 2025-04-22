using System.Diagnostics;
using BurgerPanelBL;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ProvincieInCijfersManager  _provincieInCijfersManager;
    
    public HomeController(ILogger<HomeController> logger, ProvincieInCijfersManager provincieInCijfersManager)
    {
        _logger = logger;
        _provincieInCijfersManager = provincieInCijfersManager;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        string code = _provincieInCijfersManager.GetGemeenteCode("Antwerpen").GetAwaiter().GetResult();
        int percentage = _provincieInCijfersManager.GetPercentageMalePopFromGemeente(code).GetAwaiter().GetResult();
        int pop = _provincieInCijfersManager.GetAmountOfResidentsOfGemeente(code).GetAwaiter().GetResult();
        var test = _provincieInCijfersManager.GetAmountOfPeopleWithBelgianNationalityInGemeente(code).GetAwaiter().GetResult();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}