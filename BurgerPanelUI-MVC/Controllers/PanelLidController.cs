using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]/")]
public class PanelLidController : Controller
{
    private readonly ILogger<PanelLidController> _logger;
    private readonly UserManager _userManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    public PanelLidController(UserManager userManager, IOrganizationManager organizationManager, IPanelManager panelManager)
    {
        _userManager = userManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
    }

    [Route("Enquete")]
    public ViewResult Enquete()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var panel = _panelManager.GetPanelFromPanelLidByUser(user);
        
        return View(panel.Enquete);
    }
    
}