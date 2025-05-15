using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("{tenant}/api/[controller]")]
public class AdminsController : Controller
{
    
}