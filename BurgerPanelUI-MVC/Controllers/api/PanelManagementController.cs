using System.Security.Claims;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/{panelId}/[controller]")]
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
    
    [HttpPost("AddRecommendation")]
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
            Visibility = dto.Visibility,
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
    
    [HttpPost("addPanel")]
    public async Task<IActionResult> AddPanel(Guid organizationId,[FromBody]string topic)
    {
        var user = await _userManager.GetUserAsync(User);

        await _panelManager.AddAsync(p =>
        {
            p.Topic = topic;
            p.Organization = _organizationManager.GetByIdAsync(organizationId).GetAwaiter().GetResult();
            p.TenantId = user.TenantId;
            p.Participants = new List<PanelParticipant>();
            p.Phases = new List<Phase>();
        });
        
        return Created(); 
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

    [HttpGet("GetResults")]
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