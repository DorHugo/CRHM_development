using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models;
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
    [Route("Facilitations")]
    public async Task<ViewResult> Facilitations(Guid panelId)
    {
        var panel = await panelManager.GetByIdAsync(panelId);
        if (panel == null)
            return View();
        ViewBag.panel = panel;
        
        var facilitations = await facilitationManager.GetFacilitationsFromPanelId(panelId);
        return View(facilitations.ToList());
    }

    [Route("RecommendationPage")]
    public async Task<ViewResult> RecommendationPage(Guid panelId)
    {
        ViewBag.panel = await panelManager.GetByIdAsync(panelId);
        
        var aanbevelingen = await panelManager.GetRecommendationsForPanel(panelId);
        var aanbeviningenIsNotFinished = aanbevelingen.Where(r => r.IsFinished == false);
        
        var voteCounts = new Dictionary<Guid, int>();
        foreach (var aanbeveling in aanbeviningenIsNotFinished)
        {
            var votes = await panelManager.GetVotesForRecommendation(aanbeveling);
            voteCounts[aanbeveling.RecommendationId] = votes.Count();
        }   

        ViewBag.VoteCounts = voteCounts;
        return View(aanbeviningenIsNotFinished);
    }


    [Route("Settings/{recId}")]
    public ViewResult Settings(Guid recId)
    {
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult()
            .FirstOrDefault(r => r.RecommendationId == recId);
        if (recommendation != null)
        {
            var model = new RecommendationSettingsViewModel
            {
                RecommendationId = recommendation.RecommendationId,
                Visibility = recommendation.Visibility,
                DueDate = recommendation.DueDate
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
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult()
            .FirstOrDefault(r => r.RecommendationId == recId);
        var votes = panelManager.GetVotesForRecommendation(recommendation ?? throw new InvalidOperationException())
            .GetAwaiter().GetResult();
        voteCounts[recommendation.RecommendationId] = votes.Count();
        return View(recommendation);
    }

    [Route("Voting/{recId}")]
    public ViewResult Voting(Guid recId)
    {
        ViewBag.Panels = panelManager.GetAllAsync().ToListAsync();
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult()
            .FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }

    [HttpGet("GetAllResults")]
    public IActionResult GetAllResults(Guid panelId)
    {
        var finishedRecs = panelManager.GetRecommendationsForPanel(panelId).GetAwaiter().GetResult()
            .Where(r => r.IsFinished)
            .ToList();
        foreach (var finishedRec in finishedRecs)
        foreach (var vote in panelManager.GetVotesForRecommendation(finishedRec).GetAwaiter().GetResult())
            finishedRec.Votes.Add(vote);

        var viewModel = finishedRecs.Select(r => new RecommendationResultViewModel
        {
            Recommendation = r,
            TotalVotes = r.Votes.Count / 2,
            YesVotes = r.Votes.Count(v => v.Voted == VoteType.Akkoord) / 2,
            NoVotes = r.Votes.Count(v => v.Voted == VoteType.NietAkkoord) / 2,
            AbstainVotes = r.Votes.Count(v => v.Voted == VoteType.Onthouden) / 2
        }).ToList();

        return View(viewModel);
    }

    [Route("addNewPanel")]
    public async Task<RedirectToActionResult> CreatePanel()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("MyPanels", "Organization");
        var organization = await organizationManager.GetOrganizationFromUser(user);
        if (organization == null) return RedirectToAction("MyPanels", "Organization");

        var addedPanel = panelManager.AddAsync(p =>
        {
            p.Topic = "NewPanel";
            p.Organization = organization;
            p.TenantId = organization.TenantId;
        }).GetAwaiter().GetResult();

        return RedirectToAction("Dashboard", "Organization", new { panelid = addedPanel.PanelId });
    }

    [Route("EndPhase")]
    public RedirectToActionResult EndPhase(Guid panelId)
    {
        var panel = panelManager.GetPanelWithPhasesAndTasks(panelId).GetAwaiter().GetResult();
        var pastPhase = panel!.StartNextPhase();
        var currentPhase = panel.GetCurrentPhase();
        panelManager.ChangePanelPhase(pastPhase);
        panelManager.ChangePanelPhase(currentPhase);

        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
            panelManager.AddPhaseToDoItemAsync(todoItem, currentPhase);

        return RedirectToAction("Dashboard", "Organization", new { panelid = panel.PanelId });
    }
}