using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class PanelManagementController(
    IFacilitationManager facilitationManager,
    IOrganizationManager organizationManager,
    IPanelManager panelManager,
    UserManager userManager)
    : Controller
{
    private async Task<IActionResult?> ValidateTenant(Guid organizationId)
    {
        var organization = await organizationManager.GetByIdAsync(organizationId);
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        if (!organization.TenantId.Equals(user.TenantId)) return Unauthorized();

        return null;
    }

    [HttpPost("AddFacilitation/{organizationId}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> AddFacilitation(string organizationId, FacilitationDto dto)
    {
        var panel = await panelManager.GetPanelWithParticipantsByTopic(dto.PanelName);

        if (panel == null)
        {
            return BadRequest();
        }
        
        if (!Guid.TryParse(organizationId, out var organizationGuid)) return BadRequest("Ongeldige OrganizationId.");

        var resultValidation = await ValidateTenant(organizationGuid);
        if (resultValidation != null) return resultValidation;

        var facilitation = await facilitationManager.AddAsync(async void (f) =>
        {
            f.Organization = await organizationManager.GetByIdAsync(organizationGuid);
            f.Panel = panel;
            f.Date = dto.Date;
            f.Duration = dto.Duration;
            f.Meeting = dto.MeetingType;
        });

        panelManager.SendMailsTooPanelParticipantsAsync(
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
        var facilitation = await facilitationManager.GetByIdAsync(id);
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();
        if (!facilitation.TenantId.Equals(user.TenantId)) return Unauthorized();
        await facilitationManager.DeleteFacilitationByIdAsync(id);
        return NoContent();
    }

    [HttpPost("AddRecommendation/{panelId}")]
    public async Task<IActionResult> AddRecommendation(string panelId, RecommendationDto dto)
    {
        var panelWithoutRecommendation = await panelManager.GetByIdAsync(Guid.Parse(panelId));
        var panel = await panelManager.AddRecommendationToPanelAsync(dto.Title, dto.Description, dto.DueDate, new List<Vote>(), panelWithoutRecommendation);
        return CreatedAtAction(nameof(AddRecommendation), new { id = panel.Recommendations.Last().RecommendationId }, panel);
    }

    [HttpDelete("RemoveRecommendationAsync/{id}")]
    public async Task<IActionResult> DeleteRecommendation(Guid id)
    {
        await panelManager.RemoveRecommendationAsync(id);
        return NoContent();
    }

    [HttpPost("addPanel/{OrganizationId}")]
    public async Task<IActionResult> AddPanel(Guid organizationId, [FromBody] string topic)
    {
        var user = await userManager.GetUserAsync(User);
        
        if (user == null) return Unauthorized();
        
        await panelManager.AddAsync(p =>
        {
            p.Topic = topic;
            p.Organization = organizationManager.GetByIdAsync(organizationId).GetAwaiter().GetResult();
            p.TenantId = user.TenantId;
            p.Participants = new List<PanelParticipant>();
            p.Phases = new List<Phase>();
        });

        return Created();
    }
}