using BurgerPanelBL;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Controllers.api;

public class RekrutingsController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public RekrutingsController(ILogger<HomeController> logger)
    {
        _logger = logger;

    }

    public async Task<IActionResult> MakeExtraQuestion()
    {
        return View();
    }
}