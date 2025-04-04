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

    [HttpPost("AddFacilitation/{OrganizationId}")]
    public async Task<IActionResult> AddFacilitation(String organizationId, FacilitationDto dto)
    {
        if (!Guid.TryParse(organizationId, out Guid organizationGuid))
        {
            return BadRequest("Ongeldige OrganizationId.");
        }
        //TODO
        var facilitation = new Facilitation
        {
            Organization =  await _organizationManager.GetByIdAsync(organizationGuid),
            Panel = _panelManager.GetByName(dto.Panel),
            Date = dto.Date,
            Duration = dto.Duration,
            Meeting = dto.MeetingType
        };

        await _facilitationManager.AddAsync(facilitation);
        return CreatedAtAction(nameof(AddFacilitation), new { id = facilitation.FacilitationId }, facilitation);
    }
}