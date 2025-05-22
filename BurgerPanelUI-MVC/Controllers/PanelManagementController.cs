using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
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

    public async Task<ViewResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return View(new List<Facilitation>());

        var organization = await _organizationManager.GetOrganizationFromTenant(user.TenantId, Guid.Parse(user.Id));
        if (organization.FirstOrDefault() == null) return View(new List<Facilitation>());

        ViewBag.OrganizationId = organization.First().OrganizationId;
        ViewBag.Panels = _panelManager.GetPanelsFromOrganizationIdWithCodes(organization.First().OrganizationId);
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
    public  async Task<ViewResult> RecommendationPage()
    {
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();
        var aanbevelingen = _panelManager.GetRecommendations().ToList();
        return View(aanbevelingen);
    }
    
    [Route("Details/{recId}")]  
    public ViewResult Details(Guid recId)
    {
        var recommendation = _panelManager.GetRecommendations().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }
    
    [Route("Voting/{recId}")]  
    public ViewResult Voting(Guid recId)
    {
        var recommendation = _panelManager.GetRecommendations().FirstOrDefault(r => r.RecommendationId == recId);
        return View(recommendation);
    }

    [Route("addNewPanel")]
    public RedirectToActionResult CreatePanel(/*[FromBody] CreatePanelDto dto*/)
    {
        var user = _userManager.GetUserAsync(User).Result;
        var organization = _organizationManager.GetOrganizationFromUser(user);

       // var panel = _panelManager.AddPanel(dto.Topic, dto.Objective, dto.StartDate,dto.EndDate,organization);
       var panel = _panelManager.AddPanel("PLS", "WERK", DateOnly.FromDateTime(DateTime.UtcNow), DateOnly.FromDateTime(DateTime.UtcNow),organization);

        var phases = _panelManager.GetAllPhases();

        foreach (var phase in phases)
        {
            _panelManager.AddPanelPhase(phase,panel);
        }
        panel.StartNextPhase();
        _panelManager.ChangeAsync(panel);
        var panelwithTasks = _panelManager.GetPanelWithPhasesAndTasks(panel.PanelId);
        var currentPhase = panelwithTasks.GetCurrentPhase();
        _panelManager.ChangePanelPhase(currentPhase);
        
        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
        {
            _panelManager.AddPhaseToDoItem(todoItem,currentPhase);
        }
        
        return RedirectToAction("Dashboard","Organization",new {panelid = panel.PanelId});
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