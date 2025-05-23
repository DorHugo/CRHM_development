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
    public HomeController()
    {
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