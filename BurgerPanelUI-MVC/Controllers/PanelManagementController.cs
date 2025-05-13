using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Xunit.Sdk;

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
    
    [Route("RecommendationPage")]
    public async Task<ViewResult> RecommendationPage()
    {
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
        var aanbevelingen = _panelManager.GetRecommendations().Where(r => r.IsFinished == false).ToList();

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
        var recommendation = _panelManager.GetRecommendations().FirstOrDefault(r => r.RecommendationId == recId);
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
        var recommendation = _panelManager.GetRecommendations().FirstOrDefault(r => r.RecommendationId == recId);
        var votes = _panelManager.GetVotesForRecommendation(recommendation ?? throw new InvalidOperationException());
        voteCounts[recommendation.RecommendationId] = votes.Count();
        return View(recommendation);
    }
    
    [Route("Voting/{recId}")]  
    public ViewResult Voting(Guid recId)
    {
        ViewBag.Panels = _panelManager.GetAllAsync().ToListAsync();
        var recommendation = _panelManager.GetRecommendations().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }
}