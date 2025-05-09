using BurgerPanelBL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Route("{tenant}/[controller]")]
public class AccountController : Controller
{
    private UserManager _userManager;

    public AccountController(UserManager userManager)
    {
        _userManager = userManager;

    }
    
    [HttpGet("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View("../Accounts/LoginWithCode");
    }
    
}