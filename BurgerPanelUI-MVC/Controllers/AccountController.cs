using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL;
using BurgerPanelDAL.DBContext_package;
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
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly UserManager _userManager;

    public AccountController(ILogger<HomeController> logger, BurgerPanelDbContext burgerPanelDbContext,
        SignInManager<UserClass> signInManager,IRecruitmentManager recruitmentManager,IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _userManager = new UserManager(burgerPanelDbContext,httpContextAccessor);
        _signInManager = signInManager;
        _recruitmentManager = recruitmentManager;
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
        var recruitment = _recruitmentManager.GetRecruitmentWithPanel(userId);
        ViewBag.Recuitment = recruitment;
        return View(new SignupViewModel());
    }
    [HttpPost("/SignUpWithPanelLi")]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult>  SignUpWithPanelLid([FromBody] SignupViewModel signupViewModel)
    {
        if (!ModelState.IsValid)
        {
            // Als het model niet geldig is, herlaad de view met de model-fouten.
            return View(signupViewModel);
        }
        return RedirectToAction("ExtraVragen");
    }
    [Route("/extraVragen")]
    public IActionResult  ExtraVragen()
    {
        var qrCode = _userManager.GenerateQrCode("test56");
        
        return File(qrCode, "image/png");
    }
}
