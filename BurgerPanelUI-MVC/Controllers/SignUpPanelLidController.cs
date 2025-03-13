using BurgerPanelBL;
using BurgerPanelDAL;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Controllers;

[Route("/SignUpWithPanelLid/")]
public class SignUpPanelLidController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SignInManager<UserClass> _signInManager;
    private readonly UserManager _userManager;

    public SignUpPanelLidController(ILogger<HomeController> logger, BurgerPanelDbContext burgerPanelDbContext,
        SignInManager<UserClass> signInManager, IOptions<AppSettings> appSettings)
    {
        _logger = logger;
        _userManager = new UserManager(burgerPanelDbContext, appSettings);
        _signInManager = signInManager;
    }

    [HttpGet("/LoginWithCode")]
    public IActionResult LoginWithCode()
    {
        return View();
    }

    [HttpPost("/LoginWithCode/{code}")]
    [HttpPost("/LoginWithCode")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginWithCodeAsync(string code)
    {
        var user = _userManager.CheckCodeExists(code).Result;
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid code - Probeer nog een keer");
            return LoginWithCode();
        }

        await _signInManager.SignInAsync(user, false);
        return RedirectToAction("SignUpPanelLid", new { userId = user.Id });
    }

    [Route("/SignUpWithPanelLid/{userId}")]
    public ViewResult SignUpPanelLid(string userId)
    {
        /* TO DO: var BurgerPanelVragen = _userManager.GetBurgerPanelWithQuestions(userId) */
        List<string> ExtraVragen = new List<string>();
        List<string> options = new List<string>();
        ExtraVragen.Add("Hier komt je vraag tekst");
        options.Add("optie1");
        options.Add("optie2");
        options.Add("optie3");

        return View();
    }

    [HttpPost("/SignUpWithPanelLid/{userId}")]
    public ViewResult SignUpWithPanelLid()
    {
        return View();
    }
}