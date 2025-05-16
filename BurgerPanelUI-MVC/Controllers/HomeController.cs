using System.Diagnostics;
using BurgerPanelBL;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{

    private readonly UserManager _userManager;
    public HomeController(UserManager userManager)
    {
        _userManager = userManager;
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