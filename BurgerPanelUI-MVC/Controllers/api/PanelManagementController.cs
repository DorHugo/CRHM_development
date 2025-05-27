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
        var panel = await _panelManager.GetPanelWithParticipantsByTopic(dto.PanelName);

        if (!Guid.TryParse(organizationId, out Guid organizationGuid))
        {
            return BadRequest("Ongeldige OrganizationId.");
        }

        var resultValidation = await ValidateTenant(organizationGuid);
        if (resultValidation != null)
        {
            return resultValidation;
        }

        if (panel == null)
        {
            return BadRequest();
        }
        
        var facilitation = await _facilitationManager.AddAsync(async void (f) =>
        {
            f.Organization =  await _organizationManager.GetByIdAsync(organizationGuid);
            f.Panel = panel;
            f.Date = dto.Date;
            f.Duration = dto.Duration;
            f.Meeting = dto.MeetingType;
            f.NameBuildingComplex = dto.NameBuildingComplex;
            f.MeetingRoomCapacity = dto.MeetingRoomCapacity;
            f.NameMeetingRoom = dto.NameMeetingRoom;
        });
        
        _panelManager.SendMailsTooPanelParticipantsAsync(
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
        await _facilitationManager.DeleteFacilitationByIdAsync(id);
        return NoContent();
    }
    
    [HttpPost("AddRecommendation")]
    public async Task<IActionResult> AddRecommendation(RecommendationDto dto)
    {
        var panel = await _panelManager.GetPanelWithParticipantsByTopic(dto.PanelName);
        if (panel == null)
        {
            return NotFound();
        }
        await _panelManager.AddRecommendationToPanelAsync(dto.Title, dto.Description, dto.DueDate, new List<Vote>(), panel, dto.Visibility, false);
        return Ok();
    }

    [HttpDelete("RemoveRecommendationAsync/{id}")]
    public async Task<IActionResult> DeleteRecommendation(Guid id)
    {
        await _panelManager.RemoveRecommendationAsync(id);
        return NoContent(); 
    }
    
    
    [HttpGet("GetDocumenten/{panelId}")]
    public async Task<IActionResult> GetDocumenten(Guid panelId)
    {
        var documenten = await _panelManager.GetDocumentsFromPanel(panelId);
        
        return Ok(documenten.Select(d => new 
        {
            SelectId = d.DocumentId.ToString(),
            SelectName = d.Title
        }));
    }
    
    [HttpGet("GetFacilitations/{panelId}")]
    public IActionResult GetFacilitations(Guid panelId)
    {
        var facilitations = _facilitationManager.GetFacilitationsFromPanelId(panelId).ToList();
        return Ok(facilitations.Select(f => new 
        {
            SelectId = f.FacilitationId.ToString(),
            SelectName = f.Date.ToString("dd/MM/yyyy"),
        }));
    }
    [HttpGet("GetPhases/{panelId}")]
    public async Task<IActionResult> GetPhases(Guid panelId)
    {
        var phases = await _panelManager.GetPanelWithPhasesAndTasks(panelId);
        if (phases == null)
            return BadRequest();
        
        return Ok(phases.Phases.Select(d => new 
        {
            SelectId = d.Phase.PhaseId,
            SelectName = d.Phase.PhaseType.ToString()
        }));
    }
    
    [HttpPost("CreatePanel")]
    public async Task<IActionResult> CreatePanel([FromBody] CreatePanelDto dto)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Unauthorized();
        }
        
        var organization = await _organizationManager.GetOrganizationFromUser(user);

        if (organization == null)
        {
            return Unauthorized();
        }
        
        var panel = await _panelManager.AddAsync(p =>
        {
            p.Topic = dto.Topic;
            p.Objective = dto.Objective;
            p.StartDate = dto.StartDate;
            p.EndDate = dto.EndDate;
            p.Organization = organization;
            p.TenantId = user.TenantId;
            p.Phases = new List<PanelPhase>();
        });

        var phases = _panelManager.GetAllPhases();

        foreach (var phase in phases)
        {
            _panelManager.AddPanelPhase(phase,panel);
        }
        await _panelManager.ChangeAsync(panel);
        var panelwithTasks = await _panelManager.GetPanelWithPhasesAndTasks(panel.PanelId);
        if(panelwithTasks == null)
            return BadRequest();
        
        var currentPhase = panelwithTasks.GetCurrentPhase();
        _panelManager.ChangePanelPhase(currentPhase);
        
        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
        {
            await _panelManager.AddPhaseToDoItemAsync(todoItem,currentPhase);
        }

        return Ok(panel.PanelId);
    }
    
    [HttpGet("GetPanel/{panelId}")]
    public async Task<IActionResult> GetPanel(Guid panelId)
    {
        var panel = await _panelManager.GetByIdAsync(panelId);

        if (panel == null)
        {
            return NotFound();
        }
        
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
        var recommendation = (await _panelManager.GetRecommendations())
            .FirstOrDefault(r => r.RecommendationId == recGuid);

        if (recommendation == null)
        {
            return NotFound("Recommendation niet gevonden.");
        }

        recommendation = await _panelManager.AddVoteToRecommendationAsync(dto.Voted, recommendation.RecommendationId, Guid.Parse(userIdClaim), dto.Comment, recommendation);
        var vote = recommendation.Votes.Last();
        return CreatedAtAction(nameof(AddVote), new { id = vote.VoteId }, vote);
    }
    
    [HttpPost("UpdateSettings")]
    public IActionResult UpdateSettings(RecommendationSettingsViewModel model)
    {
        var recommendation = _panelManager.GetRecommendations().GetAwaiter().GetResult()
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

        var recommendation = (await _panelManager.GetRecommendations())
            .FirstOrDefault(r => r.RecommendationId == recGuid) ?? throw new InvalidOperationException();

        var votes = (await _panelManager.GetVotesForRecommendation(recommendation)).ToList();

        var voteDisplayList = votes.Select(vote => new VoteDisplayViewModel
        {
            UserName = _userManager.FindByIdAsync(vote.UserId.ToString()).GetAwaiter().GetResult()?.UserName ?? "Onbekend",
            Voted = vote.Voted.ToString(),
            Comment = vote.Comment ?? null
        }).ToList();

        return PartialView("_VoteListPartial", voteDisplayList);
    }

    [HttpGet("Endvoting/{recId}")]
    public IActionResult EndVoting(string recId)
    {
        if (!Guid.TryParse(recId, out Guid recGuid))
        {
            return BadRequest("Invalid recommendation ID format."); 
        }

        var recommendation = _panelManager.GetRecommendations().GetAwaiter().GetResult()
            .FirstOrDefault(r => r.RecommendationId == recGuid);

        if (recommendation == null)
        {
            return NotFound("Recommendation not found."); 
        }

        recommendation.IsFinished = true;
        _panelManager.UpdateRecommendation(recommendation);

        return RedirectToAction("RecommendationPage");
    }
    
    [HttpPost("UpdateConclusionRecommendation/{recommendationId}/{panelId}/{conclusion}")]
    public async Task<IActionResult> UpdateConclusionRecommendation(Guid recommendationId,Guid panelId,string conclusion)
    {
        var recommendations = await _panelManager.GetRecommendationsForPanel(panelId);
        if (!recommendations.Any())
            return NotFound("Recommendation not found."); 
        
        var recommendation = recommendations.ToList().FirstOrDefault(r => r.RecommendationId == recommendationId);
        
        if(recommendation == null)
            return NotFound("Recommendation not found.");
        
        recommendation.Decision = conclusion;
        _panelManager.UpdateRecommendation(recommendation);

        return RedirectToAction("GetAllResults");
    }
}