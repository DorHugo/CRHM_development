using System.Security.Claims;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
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
            f.NameBuildingComplex = dto.NameBuildingComplex;
            f.MeetingRoomCapacity = dto.MeetingRoomCapacity;
            f.NameMeetingRoom = dto.NameMeetingRoom;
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
    public async Task<IActionResult> AddRecommendation(string panelId, RecommendationDto dto)
    {
        if (!Guid.TryParse(panelId, out Guid panelGuid))
        {
            return BadRequest("Ongeldige panelId.");
        }

        var panel = _panelManager.GetByName(dto.PanelName);


        var recommendation = new Recommendation()
        {
            PanelId = panelGuid,
            Panel = panel,
            Title = dto.Title,
            Description = dto.Description,
            Visibility = dto.Visibility,
            DueDate = dto.DueDate
        };

        _panelManager.AddRecommendationToPanel(recommendation, panel);

        return Ok();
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
            return BadRequest("Invalid recommendation ID format."); 
        }

        var recommendation = _panelManager.GetRecommendations()
            .FirstOrDefault(r => r.RecommendationId == recGuid);

        if (recommendation == null)
        {
            return NotFound("Recommendation not found."); 
        }

        recommendation.IsFinished = true;
        _panelManager.UpdateRecommendation(recommendation);

        return RedirectToAction("RecommendationPage");
    }
}