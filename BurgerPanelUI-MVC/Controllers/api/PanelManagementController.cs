using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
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

    private async Task<IActionResult?> ValidateTenant(Guid organizationId)
    {
        var organization = await _organizationManager.GetByIdAsync(organizationId);
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        if (!organization.TenantId.Equals(user.TenantId))
        {
            return Unauthorized();
        }

        return null;
    }

    [HttpPost("AddFacilitation/{organizationId}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> AddFacilitation(String organizationId, FacilitationDto dto)
    {
        var panel = _panelManager.GetByName(dto.PanelName);

        if (!Guid.TryParse(organizationId, out Guid organizationGuid))
        {
            return BadRequest("Ongeldige OrganizationId.");
        }

        var resultValidation = await ValidateTenant(organizationGuid);
        if (resultValidation != null)
        {
            return resultValidation;
        }

        var facilitation = await _facilitationManager.AddAsync(async f =>
        {
            f.Organization =  await _organizationManager.GetByIdAsync(organizationGuid);
            f.Panel = panel;
            f.Date = dto.Date;
            f.Duration = dto.Duration;
            f.Meeting = dto.MeetingType;
        });
        
        _panelManager.SendMailsTooPanelParticipants(
            panel,
            $"Nieuwe Facilitation voor {panel.Topic}",
            $"Er is een nieuwe Facilitation toegevoegd aan {panel.Topic}. Deze zal zich plaatse vinden {facilitation.Date}," +
            $"en zal {facilitation.Duration} minuten duren. En zal zich {facilitation.Meeting} plaast vinden.");

        return CreatedAtAction(nameof(AddFacilitation), new { id = facilitation.FacilitationId }, facilitation);
    }

    [HttpDelete("DeleteFacilitation/{id}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> DeleteFacilitation(Guid id)
    {
        var facilitation = await _facilitationManager.GetByIdAsync(id);
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }
        if (!facilitation.TenantId.Equals(user.TenantId))
        {
            return Unauthorized();
        }
        _facilitationManager.DeleteFacilitationById(id);
        return NoContent();
    }
    
    [HttpPost("AddRecommendation/{panelId}")]
    public async Task<IActionResult> AddRecommendation(String panelId, RecommendationDto dto)
    {
        if (!Guid.TryParse(panelId, out Guid panelGuid))
        {
            return BadRequest("Ongeldige panelId.");
        }
        var recommendation = new Recommendation()
        {
            PanelId = panelGuid,
            Panel = _panelManager.GetByName(dto.PanelName),
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate
        };

        _panelManager.AddRecommendationToPanel(recommendation,_panelManager.GetByName(dto.PanelName));
        return CreatedAtAction(nameof(AddRecommendation), new { id = recommendation.RecommendationId }, recommendation);
    }
    
    [HttpDelete("DeleteRecommendation/{id}")]
    public async Task<IActionResult> DeleteRecommendation(Guid id)
    {
        _panelManager.DeleteRecommendation(id);
        return NoContent(); 
    }
    
    
    [HttpGet("GetDocumenten/{panelId}")]
    public async Task<IActionResult> GetDocumenten(Guid panelId)
    {
        var documenten = _panelManager.GetDocumentsFromPanel(panelId);
        return Ok(documenten.Select(d => new 
        {
            SelectId = d.DocumentId.ToString(),
            SelectName = d.Title
        }));
    }
    
    [HttpGet("GetFacilitations/{panelId}")]
    public async Task<IActionResult> GetFacilitations(Guid panelId)
    {
        var faciliteiten = _facilitationManager.GetFacilitationsFromPanelId(panelId);
        return Ok(faciliteiten.Select(f => new 
        {
            SelectId = f.FacilitationId.ToString(),
            SelectName = f.Date.ToString("dd/MM/yyyy"),
        }));
    }
    [HttpGet("GetPhases/{panelId}")]
    public async Task<IActionResult> GetPhases(Guid panelId)
    {
        var documenten = _panelManager.GetPanelWithPhasesAndTasks(panelId);
        return Ok(documenten.Phases.Select(d => new 
        {
            SelectId = d.Phase.PhaseId,
            SelectName = d.Phase.PhaseType.ToString()
        }));
    }
    
    [HttpPost("CreatePanel")]
    public async Task<IActionResult> CreatePanel([FromBody] CreatePanelDto dto)
    {
        var user = await _userManager.GetUserAsync(User);
        var organization = _organizationManager.GetOrganizationFromUser(user);

        var panel = _panelManager.AddPanel(dto.Topic, dto.Objective, dto.StartDate,dto.EndDate,organization);

        var phases = _panelManager.GetAllPhases();

        foreach (var phase in phases)
        {
            _panelManager.AddPanelPhase(phase,panel);
        }
        await _panelManager.ChangeAsync(panel);
        var panelwithTasks = _panelManager.GetPanelWithPhasesAndTasks(panel.PanelId);
        var currentPhase = panelwithTasks.GetCurrentPhase();
        _panelManager.ChangePanelPhase(currentPhase);
        
        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
        {
            _panelManager.AddPhaseToDoItem(todoItem,currentPhase);
        }

        return Ok(panel.PanelId);
    }
    
    [HttpGet("GetPanel/{panelId}")]
    public async Task<IActionResult> GetPanel(Guid panelId)
    {
        var panel = await _panelManager.GetByIdAsync(panelId);
        return Ok(new CreatePanelDto
        {
            Topic = panel.Topic,
            Objective = panel.Objective,
            StartDate = panel.StartDate,
            EndDate = panel.EndDate
        });
    }
    
    [HttpPost("UpdatePanel/{panelId}")]
    public async Task<IActionResult> UpdatePanel(Guid panelId,[FromBody] CreatePanelDto dto)
    {
        var panel = await _panelManager.GetPanelWithAllByIdAsync(panelId);
        
        if(panel == null)
            return NotFound();
        
        panel.Topic = dto.Topic;
        panel.Objective = dto.Objective;
        panel.StartDate = dto.StartDate;
        panel.EndDate = dto.EndDate;
        
        await _panelManager.ChangeAsync(panel);
        
        return Ok();
    }
    
}