using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]")]
public class PanelManagementController : Controller
{
    private readonly IFacilitationManager _facilitationManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly UserManager _userManager;

    public PanelManagementController(IFacilitationManager facilitationManager, IOrganizationManager organizationManager,
        IPanelManager panelManager, UserManager userManager)
    {
        _facilitationManager = facilitationManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _userManager = userManager;
    }

    [Route("Index")]
    public async Task<ViewResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return View(new List<Facilitation>());

        var organization = await _organizationManager.GetOrganizationFromTenant(user.TenantId, Guid.Parse(user.Id));
        if (organization.FirstOrDefault() == null) return View(new List<Facilitation>());

        ViewBag.OrganizationId = organization.First().OrganizationId;
        ViewBag.Panels = _panelManager.GetPanelsFromOrganizationId(organization.First().OrganizationId);
        var facilitations = new List<Facilitation>();

        await foreach (var facilitation in _facilitationManager.GetAllAsync())
        {
            facilitation.Organization = await _organizationManager.GetByIdAsync(facilitation.OrganizationId);
            facilitation.Panel = await _panelManager.GetByIdAsync(facilitation.PanelId);
            facilitations.Add(facilitation);
        }

        return View(facilitations);
    }
}