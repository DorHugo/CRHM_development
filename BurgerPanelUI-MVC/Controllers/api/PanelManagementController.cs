using System.Security.Claims;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Xunit.Sdk;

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
    public async Task<IActionResult> AddFacilitation(String organizationId, FacilitationDto dto)
    {
        if (!Guid.TryParse(organizationId, out Guid organizationGuid))
        {
            return BadRequest("Ongeldige OrganizationId.");
        }
        
        var facilitation = new Facilitation
        {
            Organization =  await _organizationManager.GetByIdAsync(organizationGuid),
            Panel = _panelManager.GetByName(dto.PanelName),
            Date = dto.Date,
            Duration = dto.Duration,
            Meeting = dto.MeetingType
        };

        await _facilitationManager.AddAsync(facilitation);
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
    
    [HttpPost("AddVote/{recId}")]
    public async Task<IActionResult> AddVote(String recId, VoteDto dto)
    {
        if (!Guid.TryParse(recId, out Guid recGuid))
        {
            return BadRequest("Ongeldige OrganizationId.");
        }
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null)
        {
            return Unauthorized(); 
        }
        var vote = new Vote
        {
            Voted = dto.Voted,
            RecommendationId = recGuid,
            UserId = Guid.Parse(userIdClaim)
        };
        var recommendation = _panelManager.GetRecommendations().FirstOrDefault(r => r.RecommendationId == recGuid);
        _panelManager.AddVoteToRecommendation(vote,recommendation ?? throw new InvalidOperationException());
        return CreatedAtAction(nameof(AddVote), new { id = vote.VoteId }, vote);
    }
    
    [HttpPost]
    public IActionResult UpdateSettings(RecommendationSettingsViewModel model)
    {
        var recommendation = _panelManager.GetRecommendations()
            .FirstOrDefault(r => r.RecommendationId == model.RecommendationId);

        if (recommendation == null) return NotFound();

        recommendation.Visibility = model.Visibility;
        recommendation.DueDate = model.DueDate;

        _panelManager.UpdateRecommendation(recommendation);

        TempData["SuccessMessage"] = "Instellingen succesvol opgeslagen.";
        return RedirectToAction("RecommendationPage", new { id = model.RecommendationId });
    }
}