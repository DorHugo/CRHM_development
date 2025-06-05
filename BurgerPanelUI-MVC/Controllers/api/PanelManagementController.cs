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
        if (user == null || organization == null) return Unauthorized();

        if (!organization.TenantId.Equals(user.TenantId)) return Unauthorized();

        return null;
    }

    [HttpPost("AddFacilitation/{panelId}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> AddFacilitation(Guid panelId, FacilitationDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        if (dto.Date.Kind == DateTimeKind.Unspecified)
        {
            dto.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Local);
        }
        dto.Date = dto.Date.ToUniversalTime();

        var panel = await panelManager.GetByIdAsync(panelId);

        if (panel == null) return BadRequest();
        var organization = organizationManager.GetOrganizationFromPanel(panelId);

        var facilitation = await facilitationManager.AddAsync(async void (f) =>
        {
            f.Organization = organization;
            f.Panel = panel;
            f.Date = dto.Date;
            f.Duration = dto.Duration;
            f.Meeting = dto.MeetingType;
            f.NameBuildingComplex = dto.NameBuildingComplex;
            f.MeetingRoomCapacity = dto.MeetingRoomCapacity;
            f.NameMeetingRoom = dto.NameMeetingRoom;
        });

        panelManager.SendMailsTooPanelParticipantsAsync(
            panel,
            $"Nieuwe Facilitation voor {panel.Topic}",
            $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"" />
  <title>Nieuwe Facilitation</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f4;
      font-family: Arial, sans-serif;
      color: #333333;
    }}
    .email-container {{
      max-width: 600px;
      margin: 40px auto;
      background-color: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .email-header {{
      background-color: #005b96;
      padding: 20px;
      text-align: center;
    }}
    .email-header h1 {{
      margin: 0;
      font-size: 24px;
      color: #ffffff;
      font-weight: normal;
    }}
    .email-body {{
      padding: 20px 30px;
      line-height: 1.6;
    }}
    .email-body p {{
      margin: 0 0 16px;
    }}
    .details {{
      background-color: #f0f0f0;
      padding: 15px;
      border-radius: 4px;
      margin: 16px 0;
    }}
    .details p {{
      margin: 8px 0;
    }}
    .email-footer {{
      background-color: #f0f0f0;
      padding: 15px 30px;
      font-size: 14px;
      color: #777777;
    }}
    .email-footer p {{
      margin: 0;
    }}
  </style>
</head>

<body>
  <div class=""email-container"">
    <!-- Header -->
    <div class=""email-header"">
      <h1>Nieuwe facilitation toegevoegd</h1>
    </div>

    <!-- Body -->
    <div class=""email-body"">
      <p>Geachte <strong>[Naam]</strong>,</p>

      <p>
        Er is een nieuwe facilitation toegevoegd aan het panel over <strong>{panel.Topic}</strong>. 
        Hieronder vindt u de details:
      </p>

      <div class=""details"">
        <p><strong>Datum:</strong> {facilitation.Date.ToShortDateString()}</p>
        <p><strong>Duur:</strong> {facilitation.Duration} minuten</p>
        <p><strong>Locatie / Meeting:</strong> {facilitation.Meeting}</p>
      </div>

      <p>
        Mocht u vragen hebben of meer informatie nodig hebben, neem dan gerust contact met ons op.
      </p>

      <p>
        Met vriendelijke groet,<br />
        Het Facilitatie­team<br />
        <em>[Naam organisatie]</em>
      </p>
    </div>

    <!-- Footer -->
    <div class=""email-footer"">
      <p>
        U ontvangt deze e-mail omdat u betrokken bent bij het panel over <strong>{panel.Topic}</strong>. 
        Voor vragen kunt u contact opnemen via <a href=""mailto:info@organisatie.nl"">info@organisatie.nl</a>.
      </p>
    </div>
  </div>
</body>
</html>
");

        return CreatedAtAction(nameof(AddFacilitation), new { id = facilitation.FacilitationId }, facilitation);
    }

    [HttpDelete("DeleteFacilitation/{id}")]
    [Authorize(Roles = "Organisatie")]
    public async Task<IActionResult> DeleteFacilitation(Guid id)
    {
        var facilitation = await facilitationManager.GetByIdAsync(id);
        var user = await userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();
        if (facilitation is null || !facilitation.TenantId.Equals(user.TenantId)) return Unauthorized();
        await facilitationManager.DeleteFacilitationByIdAsync(id);
        return NoContent();
    }

    [HttpPost("AddRecommendation")]
    public async Task<IActionResult> AddRecommendation(RecommendationDto dto)
    {
        var panel = await panelManager.GetPanelWithParticipantsByTopic(dto.PanelName);
        if (panel == null) return NotFound();
        if (dto.DueDate.Kind == DateTimeKind.Unspecified)
        {
            // Neem aan dat de datum in Local tijd is
            dto.DueDate = DateTime.SpecifyKind(dto.DueDate, DateTimeKind.Local);
        }

        // Converteer naar UTC
        dto.DueDate = dto.DueDate.ToUniversalTime();
        await panelManager.AddRecommendationToPanelAsync(dto.Title, dto.Description, dto.DueDate, new List<Vote>(),
            panel, dto.Visibility, false);
        return Ok();
    }

    [HttpDelete("RemoveRecommendationAsync/{id}")]
    public async Task<IActionResult> DeleteRecommendation(Guid id)
    {
        await panelManager.RemoveRecommendationAsync(id);
        return NoContent();
    }


    [HttpGet("GetDocumenten/{panelId}")]
    public async Task<IActionResult> GetDocumenten(Guid panelId)
    {
        var documenten = await panelManager.GetDocumentsFromPanel(panelId);

        return Ok(documenten.Select(d => new
        {
            SelectId = d.DocumentId.ToString(),
            SelectName = d.Title
        }));
    }

    [HttpGet("GetFacilitations/{panelId}")]
    public IActionResult GetFacilitations(Guid panelId)
    {
        var facilitations = facilitationManager.GetFacilitationsFromPanelId(panelId).GetAwaiter().GetResult().ToList();
        return Ok(facilitations.Select(f => new
        {
            SelectId = f.FacilitationId.ToString(),
            SelectName = f.Date.ToString("dd/MM/yyyy")
        }));
    }

    [HttpGet("GetPhases/{panelId}")]
    public async Task<IActionResult> GetPhases(Guid panelId)
    {
        var phases = await panelManager.GetPanelWithPhasesAndTasks(panelId);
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
        var user = await userManager.GetUserAsync(User);

        if (user == null) return Unauthorized();

        var organization = await organizationManager.GetOrganizationFromUser(user);

        if (organization == null) return Unauthorized();

        var panel = await panelManager.AddAsync(p =>
        {
            p.Topic = dto.Topic;
            p.Objective = dto.Objective;
            p.StartDate = dto.StartDate;
            p.EndDate = dto.EndDate;
            p.Organization = organization;
            p.TenantId = user.TenantId;
            p.Phases = new List<PanelPhase>();
        });

        var phases = await panelManager.GetAllPhases();

        foreach (var phase in phases) panelManager.AddPanelPhase(phase, panel);
        await panelManager.ChangeAsync(panel);
        var panelwithTasks = await panelManager.GetPanelWithPhasesAndTasks(panel.PanelId);
        if (panelwithTasks == null)
            return BadRequest();

        var currentPhase = panelwithTasks.GetCurrentPhase();
        panelManager.ChangePanelPhase(currentPhase);

        foreach (var todoItem in currentPhase.Phase.PhaseTasks)
            await panelManager.AddPhaseToDoItemAsync(todoItem, currentPhase);

        return Ok(panel.PanelId);
    }

    [HttpGet("GetPanel/{panelId}")]
    public async Task<IActionResult> GetPanel(Guid panelId)
    {
        var panel = await panelManager.GetByIdAsync(panelId);

        if (panel == null) return NotFound();

        return Ok(new CreatePanelDto
        {
            Topic = panel.Topic,
            Objective = panel.Objective,
            StartDate = panel.StartDate,
            EndDate = panel.EndDate
        });
    }

    [HttpPost("UpdatePanel/{panelId}")]
    public async Task<IActionResult> UpdatePanel(Guid panelId, [FromBody] CreatePanelDto dto)
    {
        var panel = await panelManager.GetPanelWithAllByIdAsync(panelId);

        if (panel == null)
            return NotFound();

        panel.Topic = dto.Topic;
        panel.Objective = dto.Objective;
        panel.StartDate = dto.StartDate;
        panel.EndDate = dto.EndDate;

        await panelManager.ChangeAsync(panel);

        return Ok();
    }

    [HttpPost("AddVote/{recId}")]
    public async Task<IActionResult> AddVote(string recId, VoteDto dto)
    {
        if (!Guid.TryParse(recId, out var recGuid)) return BadRequest("Ongeldige RecommendationId.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized();
        var recommendation = (await panelManager.GetRecommendations())
            .FirstOrDefault(r => r.RecommendationId == recGuid);

        if (recommendation == null) return NotFound("Recommendation niet gevonden.");

        recommendation = await panelManager.AddVoteToRecommendationAsync(dto.Voted, recommendation.RecommendationId,
            Guid.Parse(userIdClaim), dto.Comment, recommendation);
        var vote = recommendation.Votes.Last();
        return CreatedAtAction(nameof(AddVote), new { id = vote.VoteId }, vote);
    }

    [HttpGet("GetVotes/{recId}")]
    public async Task<IActionResult> GetVotes(string recId)
    {
        if (!Guid.TryParse(recId, out var recGuid)) return BadRequest("Ongeldige RecommendationId.");

        var recommendation = (await panelManager.GetRecommendations())
            .FirstOrDefault(r => r.RecommendationId == recGuid) ?? throw new InvalidOperationException();

        var votes = (await panelManager.GetVotesForRecommendation(recommendation)).ToList();

        var voteDisplayList = votes.Select(vote => new VoteDisplayViewModel
        {
            UserName = userManager.FindByIdAsync(vote.UserId.ToString()).GetAwaiter().GetResult()?.UserName ??
                       "Onbekend",
            Voted = vote.Voted.ToString(),
            Comment = vote.Comment ?? null
        }).ToList();

        return PartialView("_VoteListPartial", voteDisplayList);
    }

    [HttpGet("Endvoting/{recId}")]
    public IActionResult EndVoting(string recId)
    {
        if (!Guid.TryParse(recId, out var recGuid)) return BadRequest("Invalid recommendation ID format.");

        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult()
            .FirstOrDefault(r => r.RecommendationId == recGuid);

        if (recommendation == null) return NotFound("Recommendation not found.");

        recommendation.IsFinished = true;
        panelManager.UpdateRecommendation(recommendation);

        return Ok(recommendation.PanelId.ToString());
    }


    [HttpPost("UpdateConclusionRecommendation/{recommendationId}/{panelId}/{conclusion}")]
    public async Task<IActionResult> UpdateConclusionRecommendation(Guid recommendationId, Guid panelId,
        string conclusion)
    {
        var recommendations = await panelManager.GetRecommendationsForPanel(panelId);
        var enumerable = recommendations as Recommendation[] ?? recommendations.ToArray();
        if (!enumerable.Any())
            return NotFound("Recommendation not found.");

        var recommendation = enumerable.ToList().FirstOrDefault(r => r.RecommendationId == recommendationId);

        if (recommendation == null)
            return NotFound("Recommendation not found.");

        recommendation.Decision = conclusion;
        await panelManager.UpdateRecommendation(recommendation);

        return RedirectToAction("GetAllResults");
    }
}