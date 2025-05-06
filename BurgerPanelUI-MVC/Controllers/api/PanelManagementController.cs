using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;


[ApiController]
[Route("api/[controller]")]
public class PanelManagementController : Controller
{
    private readonly IFacilitationManager _facilitationManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;

    public PanelManagementController(IFacilitationManager facilitationManager, IOrganizationManager organizationManager, IPanelManager panelManager)
    {
        _facilitationManager = facilitationManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
    }

    [HttpPost("AddFacilitation/{organizationId}")]
    public async Task<IActionResult> AddFacilitation(Guid organizationId, FacilitationDto dto)
    {
        var panel = _panelManager.GetByName(dto.PanelName);

        var facilitation = new Facilitation
        {
            Organization =  await _organizationManager.GetByIdAsync(organizationId),
            Panel = panel,
            Date = dto.Date,
            Duration = dto.Duration,
            Meeting = dto.MeetingType
        };

        await _facilitationManager.AddAsync(facilitation);
        
        _panelManager.SendMailsTooPanelParticipants(
            panel,
            $"Nieuwe Facilitation voor {panel.Topic}",
            $"Er is een nieuwe Facilitation toegevoegd aan {panel.Topic}. Deze zal zich plaatse vinden {facilitation.Date}," +
            $"en zal {facilitation.Duration} minuten duren. En zal zich {facilitation.Meeting} plaast vinden.");
        return CreatedAtAction(nameof(AddFacilitation), new { id = facilitation.FacilitationId }, facilitation);
    }
    
    [HttpDelete("DeleteFacilitation/{id}")]
    public async Task<IActionResult> DeleteFacilitation(Guid id)
    {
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