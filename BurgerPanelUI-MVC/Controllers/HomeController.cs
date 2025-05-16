using System.Diagnostics;
using BurgerPanelBL;
using BurgerPanelBL.ProvinciesInCijfersApi;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);

        if (RouteData.Values.TryGetValue("tenant", out var tenantObj) && tenantObj is string tenant && !string.IsNullOrWhiteSpace(tenant))
        {
            ViewData["Tenant"] = tenant;
        }
        else
        {
            ViewData["Tenant"] = null; 
        }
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
