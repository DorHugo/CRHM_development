using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class HomesController(IPanelManager panelManager, IOrganizationManager organizationManager) : Controller
{
    [HttpGet("GetTimeLine/{panelId}")]
    public IActionResult TimeLinePartial(Guid panelId)
    {
        var timeLine = panelManager.GetTimeLineFromPanelId(panelId).GetAwaiter().GetResult();

        return PartialView("_TimeLinePartial", timeLine);
    }

    [HttpGet("GetDocuments/{panelId}")]
    public async Task<IActionResult> DocumentsPartial(Guid panelId)
    {
        var documents = await panelManager.GetDocumentsFromPanel(panelId);

        return PartialView("_DocumentsPartials", documents);
    }

    [HttpGet("GetResults/{panelId}")]
    public async Task<IActionResult> ResultsPartial(Guid panelId)
    {
        var recommendations = await panelManager.GetRecommendationsForPanel(panelId);

        return PartialView("_ResultsPartial", recommendations);
    }

    [HttpGet("GetAnnouncements/{panelId}")]
    public IActionResult AnnouncementsPartial(Guid panelId)
    {
        var announcements = organizationManager.GetAnnouncementsFromPanel(panelId).GetAwaiter().GetResult();

        return PartialView("_AnnouncementsPartial", announcements);
    }
}