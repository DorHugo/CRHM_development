using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit.Sdk;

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
    
    [Route("RecommendationPage/{recId?}")]
    public async Task<ViewResult> RecommendationPage(Guid? recId)
    {
        ViewBag.HighlightedRecommendationId = recId;

        ViewBag.Panels = await panelManager.GetAllAsync().ToListAsync();
        var aanbevelingen = (await panelManager.GetRecommendations()).Where(r => r.IsFinished == false).ToList();

        var voteCounts = new Dictionary<Guid, int>();
        foreach (var aanbeveling in aanbevelingen)
        {
            var votes = panelManager.GetVotesForRecommendation(aanbeveling);
            voteCounts[aanbeveling.RecommendationId] = votes.Count();
        }

        ViewBag.VoteCounts = voteCounts;
        return View(aanbevelingen);
    }


    [Route("Settings/{recId}")]  
    public ViewResult Settings(Guid recId)
    {
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        if (recommendation != null)
        {
            var model = new RecommendationSettingsViewModel
            {
                RecommendationId = recommendation.RecommendationId,
                Visibility = recommendation.Visibility,
                DueDate = recommendation.DueDate,
            };
            return View(model);
        }
        throw new Exception("Recommendation not found");
    }

    
    [Route("Details/{recId}")]  
    public ViewResult Details(Guid recId)
    {
        ViewBag.Panels = panelManager.GetAllAsync().ToListAsync();
        var voteCounts = new Dictionary<Guid, int>();
        if (voteCounts == null) throw new ArgumentNullException(nameof(voteCounts));
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        var votes = panelManager.GetVotesForRecommendation(recommendation ?? throw new InvalidOperationException());
        voteCounts[recommendation.RecommendationId] = votes.Count();
        return View(recommendation);
    }
    
    [Route("Voting/{recId}")]  
    public ViewResult Voting(Guid recId)
    {
        ViewBag.Panels = panelManager.GetAllAsync().ToListAsync();
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }
    

    [Route("EndPhase")]
    public RedirectToActionResult EndPhase(Guid panelId)
    {
        var panel = _panelManager.GetPanelWithPhasesAndTasks(panelId);
        var pastPhase = panel.StartNextPhase();
        var currentPhase = panel.GetCurrentPhase();
        _panelManager.ChangePanelPhase(pastPhase);
        _panelManager.ChangePanelPhase(currentPhase);
        
        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
        {
            _panelManager.AddPhaseToDoItem(todoItem,currentPhase);
        }
        
        

        return RedirectToAction("Dashboard","Organization",new {panelid = panel.PanelId});
    }
}