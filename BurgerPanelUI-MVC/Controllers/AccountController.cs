using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Route("/SignUpWithPanelLid")]
[Authorize]
public class AccountController : Controller
{
    public AccountController()
    {
    }
    
    public ViewResult LoginWithCode()
    {
        return View();
    }
    
 


    
}