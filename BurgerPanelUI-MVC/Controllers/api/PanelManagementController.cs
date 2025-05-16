using System.Security.Claims;
using BurgerPanelBL;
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
    private readonly UserManager _userManager;

    public PanelManagementController(IFacilitationManager facilitationManager, IOrganizationManager organizationManager, IPanelManager panelManager, UserManager userManager)
    {
        _facilitationManager = facilitationManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _userManager = userManager;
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
            DueDate = dto.DueDate,
            IsFinished = false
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
    public async Task<IActionResult> AddVote(string recId, VoteDto dto)
    {
        if (!Guid.TryParse(recId, out Guid recGuid))
        {
            return BadRequest("Ongeldige RecommendationId.");
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null)
        {
            return Unauthorized(); 
        }

        var vote = new Vote
        {
            Voted = dto.Voted,
            Comment = dto.Comment,  
            RecommendationId = recGuid,
            UserId = Guid.Parse(userIdClaim)
        };

        var recommendation = _panelManager.GetRecommendations()
            .FirstOrDefault(r => r.RecommendationId == recGuid);

        if (recommendation == null)
        {
            return NotFound("Recommendation niet gevonden.");
        }

        _panelManager.AddVoteToRecommendation(vote, recommendation);
        return CreatedAtAction(nameof(AddVote), new { id = vote.VoteId }, vote);
    }

    
    [HttpPost("UpdateSettings")]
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

    [HttpGet("GetVotes/{recId}")]
    public async Task<IActionResult> GetVotes(string recId)
    {
        if (!Guid.TryParse(recId, out Guid recGuid))
        {
            return BadRequest("Ongeldige RecommendationId.");
        }

        var recommendation = _panelManager.GetRecommendations()
            .FirstOrDefault(r => r.RecommendationId == recGuid) ?? throw new InvalidOperationException();

        var votes = _panelManager.GetVotesForRecommendation(recommendation).ToList();

        var voteDisplayList = votes.Select(vote => new VoteDisplayViewModel
        {
            UserName = _userManager.GetUserById(vote.UserId.ToString())?.UserName ?? "Onbekend",
            Voted = vote.Voted.ToString(),
            Comment = vote.Comment ?? null,
        }).ToList();

        return PartialView("_VoteListPartial", voteDisplayList);
    }

    [HttpGet("Endvoting/{recId}")]
    public IActionResult EndVoting(string recId)
    {
        if (!Guid.TryParse(recId, out Guid recGuid))
        {
            throw new ArgumentException("Invalid recommendation id");
        }
    
        var recommendation = _panelManager.GetRecommendations()
            .FirstOrDefault(r => r.RecommendationId == recGuid);
        
        if (recommendation == null)
        {
            throw new ArgumentException("No ending recommendation");
        } 
    
        recommendation.IsFinished = true;
        var panelId = recommendation.PanelId;
    
        return RedirectToAction("GetAllResults", new { panelId = panelId.ToString() });
    }

    [HttpGet("GetResults/{panelId}")]
    public async Task<IActionResult> GetAllResults(string panelId)
    {
        if (!Guid.TryParse(panelId, out Guid panelGuid))
        {
            return BadRequest("Ongeldige RecommendationId.");
        }

        var finishedRecs =  _panelManager.GetRecommendationsForPanel(panelGuid).ToList();
        return View(finishedRecs);
    }
}