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
            $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Nieuwe Facilitation toegevoegd</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 5px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#007acc; padding:20px; text-align:center; color:#ffffff;"">
              <h2 style=""margin:0; font-size:20px;"">Nieuwe Facilitation in uw panel</h2>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>
                Er is een nieuwe <strong>Facilitation</strong> toegevoegd aan het onderwerp:
                <em>{panel.Topic}</em>.
              </p>

              <p>
                <strong>Datum:</strong> {facilitation.Date}<br>
                <strong>Duur:</strong> {facilitation.Duration} minuten<br>
                <strong>Locatie/Meeting:</strong> {facilitation.Meeting}
              </p>

              <p>
                We nodigen u van harte uit om deel te nemen. Mocht u vragen hebben over
                deze bijeenkomst, neem dan gerust contact met ons op.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het Panelteam<br>
                <em>[Naam organisatie]</em>
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center; font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} [Naam organisatie]. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");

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