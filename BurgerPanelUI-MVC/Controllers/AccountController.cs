using BurgerPanelBL;
using BurgerPanelDAL;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Controllers;

[Route("/SignUpWithPanelLid/")]
[Authorize]
public class AccountController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SignInManager<UserClass> _signInManager;
    private readonly UserManager _userManager;

    public AccountController(ILogger<HomeController> logger, BurgerPanelDbContext burgerPanelDbContext,
        SignInManager<UserClass> signInManager, IOptions<AppSettings> appSettings)
    {
        _logger = logger;
        _userManager = new UserManager(burgerPanelDbContext, appSettings);
        _signInManager = signInManager;
    }

    [HttpGet("/LoginWithCode")]
    [AllowAnonymous]
    public IActionResult LoginWithCode()
    {
        return View();
    }

    [HttpPost("/LoginWithCode/{code}")]
    [HttpPost("/LoginWithCode")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> LoginWithCodeAsync(string code)
    {
        var user = await _userManager.CheckCodeExists(code);
        if (user == null)
        {
            ModelState.AddModelError("", "Invalid code");
            return LoginWithCode();
        }

        await _signInManager.SignInAsync(user, false);
        return RedirectToAction("SignUpPanelLid", new { userId = user.Id });
    }

    [Route("/SignUpWithPanelLid/{userId}")]
    public ViewResult SignUpPanelLid(string userId)
    {
        var recruitment = _userManager.GetRecruitmentWithPanel(userId);
        ViewBag.Recuitment = recruitment;
        return View();
    }
    [HttpPost("/SignUpWithPanelLid/")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public Task<IActionResult>  SignUpWithPanelLid(SignupViewModel model)
    {
        return Task.FromResult<IActionResult>(RedirectToAction("ExtraVragen"));
    }
    
    [Route("/ExtraVragen/")]
    public ViewResult ExtraVragen()
    {
        
        return View();
    }
}
