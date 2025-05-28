using System.Security.Claims;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize (Roles="PanelLid")]
[Route("{tenant}/[controller]/")]
public class PanelLidController(
    UserManager userManager,
    IPanelManager panelManager,
    DocumentProcessor documentProcessor,
    IPanelLidManager panelLidManager,
    LoggerFactory loggerFactory)
    : Controller
{
    private readonly ILogger<PanelLidController> _logger = new Logger<PanelLidController>(loggerFactory);

    [Route("DashBoard")]
    public IActionResult Dashboard()
    {
        var user = userManager.GetUserAsync(User).GetAwaiter().GetResult();
        if(user == null)
            return NotFound();
        
        var panel = panelManager.GetPanelFromPanelLidByUser(user).GetAwaiter().GetResult();
        if (panel == null)
            return NotFound();
        
        var facilitations = panelLidManager.GetAllFacilitationsForPanelLid(panel.PanelId);
        var documents = panelLidManager.GetAllDocumentsForPanelLid(panel.PanelId);
        var announcements = panelLidManager.GetAllAnnouncementsForPanelLid(panel.PanelId);
        var recommendations = panelLidManager.GetAllRecommendationsForPanelLid(panel.PanelId);

        return View(new PanelLidDashboardViewModel
        {
            Topic = panel.Topic,
            PanelId = panel.PanelId,
            Objective = panel.Objective,
            Facilitations = facilitations.ToList(),
            Documents = documents.ToList(),
            Announcements = announcements.ToList(),
            Recommendations = recommendations.ToList()
        });
    }
    
    [Route("Enquete")]
    public ViewResult Enquete(Guid panelId)
    {
        var enquete = panelLidManager.GetEnqueteForPanelLidUser(panelId);
        return View(enquete);
    }

    [Route("ProjectPagina")]
    public IActionResult ProjectPagina(Guid panelId)
    {
        return RedirectToAction("ProjectPagina","Home", new { panelId = panelId });
    }
    
    [HttpPost("AddVote")]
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
        return RedirectToAction("Dashboard", "PanelLid", new { panelId = recommendation.PanelId });
    }
    
    [Route("Voting")]
    public ViewResult Voting(Guid recId)
    {
        ViewBag.Panels = panelManager.GetAllAsync().ToListAsync();
        var recommendation = panelManager.GetRecommendations().GetAwaiter().GetResult()
            .FirstOrDefault(r => r.RecommendationId == recId);
        return View(new VoteViewModel()
        {
            Recommendation = recommendation
        });
    }
}