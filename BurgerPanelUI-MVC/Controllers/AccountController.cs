using BurgerPanelBL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Route("/SignUpWithPanelLid")]
[Authorize]
public class AccountController : Controller
{
    private UserManager _userManager;

    public AccountController(UserManager userManager)
    {
        _userManager = userManager;

    }
    

    
}