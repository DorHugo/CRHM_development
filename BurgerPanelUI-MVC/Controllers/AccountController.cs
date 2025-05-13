using System.Security.Claims;
using BurgerPanelBL;
using BurgerPanelDomain.User;
using Google.Apis.Auth.AspNetCore3;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Google.Apis.Drive.v3;

namespace BurgerPanelUI_MVC.Controllers;

[Route("{tenant}/[controller]")]
public class AccountController : Controller
{
    private readonly UserManager _userManager;
    private readonly MultiTenantSigninManager _signInManager;
    public AccountController(UserManager userManager, MultiTenantSigninManager signinManager)
    {
        _userManager = userManager;
        _signInManager = signinManager;
    }
    
    [HttpGet("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View("../Accounts/LoginWithCode");
    }

    [HttpPost]
    [AllowAnonymous]
    public IActionResult ExternalLogin(string provider)
    {
        var redirectUrl = Url.Action("ExternalLoginCallback", "Account");
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties, provider);
    }
    
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ExternalLoginCallback(string remoteError = null)
    {
        if (remoteError != null)
        {
            ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
            return Redirect("/Identity/Account/Login");
        }

        var info = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);
        if (info == null) return Redirect("/Identity/Account/Login");

        // Extract claims and create user if needed
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
    
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            // Create new user logic
            user = new UserClass { UserName = email, Email = email };
            await _userManager.CreateAsync(user);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }
}