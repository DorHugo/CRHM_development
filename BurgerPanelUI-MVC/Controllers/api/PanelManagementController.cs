using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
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
    public async Task<IActionResult> AddFacilitation(Guid organizationId, FacilitationDto dto)
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> AddFacilitation(String organizationId, FacilitationDto dto)
    {
        var panel = _panelManager.GetByName(dto.PanelName);

        var facilitation = new Facilitation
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
            Organization =  await _organizationManager.GetByIdAsync(organizationId),
            Panel = panel,
            Date = dto.Date,
            Duration = dto.Duration,
            Meeting = dto.MeetingType
        };
            f.Organization = await _organizationManager.GetByIdAsync(organizationGuid);
            f.Panel = _panelManager.GetByName(dto.PanelName);
            f.Date = dto.Date;
            f.Duration = dto.Duration;
            f.Meeting = dto.MeetingType;
        });

        await _facilitationManager.AddAsync(facilitation);
        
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
}