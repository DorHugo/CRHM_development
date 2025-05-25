using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit.Sdk;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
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
    
    [Route("Facilitations")]
    public async Task<ViewResult> Facilitations()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return View(new List<Facilitation>());

        var organization = await _organizationManager.GetOrganizationFromTenant(user.TenantId, Guid.Parse(user.Id));
        var organizationClasses = organization as OrganizationClass[] ?? organization.ToArray();
        if (organizationClasses.FirstOrDefault() == null) return View(new List<Facilitation>());

        ViewBag.OrganizationId = organizationClasses.First().OrganizationId;
        ViewBag.Panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organizationClasses.First().OrganizationId).Result.ToList();
        var facilitations = new List<Facilitation>();

        await foreach (var facilitation in _facilitationManager.GetAllAsync())
        {
            facilitation.Organization = await _organizationManager.GetByIdAsync(facilitation.OrganizationId);
            facilitation.Panel = await _panelManager.GetByIdAsync(facilitation.PanelId);
            facilitations.Add(facilitation);
        }

        return View(facilitations);
    }
    
    [Route("RecommendationPage/{recId?}")]
    public async Task<ViewResult> RecommendationPage(Guid? recId)
    {
        ViewBag.HighlightedRecommendationId = recId;

        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
        var aanbevelingen = (await _panelManager.GetRecommendations()).Where(r => r.IsFinished == false).ToList();

        var voteCounts = new Dictionary<Guid, int>();
        foreach (var aanbeveling in aanbevelingen)
        {
            var votes = _panelManager.GetVotesForRecommendation(aanbeveling);
            voteCounts[aanbeveling.RecommendationId] = votes.Count();
        }

        ViewBag.VoteCounts = voteCounts;
        return View(aanbevelingen);
    }


    [Route("Settings/{recId}")]  
    public ViewResult Settings(Guid recId)
    {
        var recommendation = _panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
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
        ViewBag.Panels = _panelManager.GetAllAsync().ToListAsync();
        var voteCounts = new Dictionary<Guid, int>();
        if (voteCounts == null) throw new ArgumentNullException(nameof(voteCounts));
        var recommendation = _panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        var votes = _panelManager.GetVotesForRecommendation(recommendation ?? throw new InvalidOperationException());
        voteCounts[recommendation.RecommendationId] = votes.Count();
        return View(recommendation);
    }
    
    [Route("Voting/{recId}")]  
    public ViewResult Voting(Guid recId)
    {
        ViewBag.Panels = _panelManager.GetAllAsync().ToListAsync();
        var recommendation = _panelManager.GetRecommendations().GetAwaiter().GetResult().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }
    
    [HttpGet("GetAllResults")]
    public IActionResult GetAllResults()
    {
        var finishedRecs = _panelManager.GetRecommendations().GetAwaiter().GetResult()
            .Where(r => r.IsFinished)
            .ToList();
        foreach (var finishedRec in finishedRecs)
        {
            foreach (var vote in _panelManager.GetVotesForRecommendation(finishedRec))
            {
                finishedRec.Votes.Add(vote);
            }
        } 
        var viewModel = finishedRecs.Select(r => new RecommendationResultViewModel
        {
            Recommendation = r,
            TotalVotes = r.Votes.Count/2,
            YesVotes = r.Votes.Count(v => v.Voted == VoteType.Akkoord)/2,
            NoVotes = r.Votes.Count(v => v.Voted == VoteType.NietAkkoord)/2,
            AbstainVotes = r.Votes.Count(v => v.Voted == VoteType.Onthouden)/2
        }).ToList();

        return View(viewModel);
    }
    
    [Route("addNewPanel")]
    public RedirectToActionResult CreatePanel()
    {
        var user = _userManager.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);

        var panelManager = _panelManager.AddAsync(p =>
        {
            p.Topic = "NewPanel";
            if (organization == null) return;
            p.Organization = organization;
            p.TenantId = organization.TenantId;
        }).GetAwaiter().GetResult();
        
        return RedirectToAction("Dashboard","Organization",new {panelid = panelManager.PanelId});
    }

    [Route("EndPhase")]
    public async Task<RedirectToActionResult> EndPhase(Guid panelId)
    {
        var panel = await _panelManager.GetPanelWithPhasesAndTasks(panelId);
        var pastPhase = panel?.StartNextPhase();
        var currentPhase = panel?.GetCurrentPhase();
        _panelManager.ChangePanelPhase(pastPhase);
        _panelManager.ChangePanelPhase(currentPhase);
        
        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
        {
            _panelManager.AddPhaseToDoItem(todoItem,currentPhase);
        }
        
        

        return RedirectToAction("Dashboard","Organization",new {panelid = panel.PanelId});
    }
}