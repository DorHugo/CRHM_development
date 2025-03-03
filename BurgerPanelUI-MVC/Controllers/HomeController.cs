using System.Diagnostics;
using BurgerPanelBL;
using BurgerPanelDAL;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SignInManager<UserClass> _signInManager;
    private readonly UserManager _userManager;

    public HomeController(ILogger<HomeController> logger, BurgerPanelDbContext burgerPanelDbContext,
        SignInManager<UserClass> signInManager, IOptions<AppSettings> appSettings)
    {
        _logger = logger;
        _userManager = new UserManager(burgerPanelDbContext, appSettings);
        _signInManager = signInManager;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet("Home/LoginWithCode")]
    public IActionResult LoginWithCode()
    {
        return View();
    }

    [HttpPost("Home/LoginWithCode/{code}")]
    [HttpPost("Home/LoginWithCode")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginWithCodeAsync(string code)
    {
        var user = _userManager.CheckCodeExists(code).Result;
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid code");
            return LoginWithCode();
        }

        await _signInManager.SignInAsync(user, false);
        return RedirectToAction("Index", "Home");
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