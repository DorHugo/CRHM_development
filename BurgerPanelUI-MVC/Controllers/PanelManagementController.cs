using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
public class PanelManagementController(
    IFacilitationManager facilitationManager,
    IOrganizationManager organizationManager,
    IPanelManager panelManager,
    UserManager userManager)
    : Controller
{
    public async Task<ViewResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return View(new List<Facilitation>());

        var organization = await organizationManager.GetOrganizationFromTenant(user.TenantId, Guid.Parse(user.Id));
        var organizationClasses = organization.ToList();
        if (organizationClasses.FirstOrDefault() == null) return View(new List<Facilitation>());

        ViewBag.OrganizationId = organizationClasses.First().OrganizationId;
        ViewBag.Panels = panelManager.GetPanelsFromOrganizationIdWithCodes(organizationClasses.First().OrganizationId);
        var facilitations = new List<Facilitation>();

        await foreach (var facilitation in facilitationManager.GetAllAsync())
        {
            facilitation.Organization = await organizationManager.GetByIdAsync(facilitation.OrganizationId);
            facilitation.Panel = await panelManager.GetByIdAsync(facilitation.PanelId);
            facilitations.Add(facilitation);
        }

        return View(facilitations);
    }

    [Route("RecommendationPage")]
    public async Task<ViewResult> RecommendationPage()
    {
        ViewBag.Panels = await panelManager.GetAllAsync().ToListAsync();
        var aanbevelingen = (await panelManager.GetRecommendations()).ToList();
        return View(aanbevelingen);
    }

    [Route("Details/{recId}")]
    public ViewResult Details(Guid recId)
    {
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }

    [Route("Voting/{recId}")]
    public ViewResult Voting(Guid recId)
    {
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }
}