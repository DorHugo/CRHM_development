using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]")]
public class PanelManagementController : Controller
{
    private readonly IFacilitationManager _facilitationManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly UserManager _userManager;
    private readonly IPanelManager _panelManager;


    public PanelManagementController(IFacilitationManager facilitationManager, IOrganizationManager organizationManager, IPanelManager panelManager, UserManager userManager)
    {
        _facilitationManager = facilitationManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _userManager = userManager;
    }
    
    [Route("Index")]
    public async Task<ViewResult> Index()
    {
        ViewBag.OrganizationId = _organizationManager.GetFirstOrganization().OrganizationId;
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
        var facilitations = new List<Facilitation>();

        await foreach (var facilitation in _facilitationManager.GetAllAsync())
        {
            facilitation.Organization = await _organizationManager.GetByIdAsync(facilitation.OrganizationId);
            facilitation.Panel = await _panelManager.GetByIdAsync(facilitation.PanelId); 
            facilitations.Add(facilitation);
        }
        
        return View(facilitations);
    }
    
    [Route("Voting")]  
    public  async Task<ViewResult> Voting()
    {
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
        var aanbevelingen = _panelManager.GetRecommendations().ToList();
        return View(aanbevelingen);
    }


}