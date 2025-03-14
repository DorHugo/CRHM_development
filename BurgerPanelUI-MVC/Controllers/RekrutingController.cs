using BurgerPanelBL;
using BurgerPanelBL.Settings;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Controllers;

public class RekrutingController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SignInManager<UserClass> _signInManager;
    private readonly UserManager _userManager;

    public RekrutingController(ILogger<HomeController> logger, BurgerPanelDbContext burgerPanelDbContext,
        SignInManager<UserClass> signInManager, IOptions<AppSettings> appSettings)
    {
        _logger = logger;
        _userManager = new UserManager(burgerPanelDbContext, appSettings);
        _signInManager = signInManager;
    }

    [HttpGet("/Rekruting")]
    [AllowAnonymous]
    public IActionResult Rekruting()
    {
        var DefaultQuestions = _userManager.GetDefaultQuestions();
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