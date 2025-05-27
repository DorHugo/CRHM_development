using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]/")]
public class PanelLidController(
    UserManager userManager,
    IPanelManager panelManager,
    DocumentProcessor documentProcessor,
    LoggerFactory loggerFactory)
    : Controller
{
    private readonly ILogger<PanelLidController> _logger = new Logger<PanelLidController>(loggerFactory);

    [Route("Enquete")]
    public ViewResult Enquete()
    {
        var user = userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var panel = panelManager.GetPanelFromPanelLidByUser(user).GetAwaiter().GetResult();

        return View(panel.Enquete);
    }

    [Route("ProjectPagina")]
    public async Task<ViewResult> ProjectPagina()
    {
        var user = await userManager.GetUserAsync(User);
        var panel = await panelManager.GetPanelFromPanelLidByUser(user);

        var projectPagina = await panelManager.GetProjectPaginaDocumentFromPanelId(panel.PanelId);
        if (projectPagina == null || projectPagina.FileType == null)
        {
            _logger.LogWarning("No Document found. returning page without document");
            return View(new ProjectPaginaDto());
        }

        var content = documentProcessor.ProcessDocument(projectPagina.Data, projectPagina.FileType, false).GetAwaiter()
            .GetResult();
        var lines = content.Split('\n');
        var title = lines[0];
        var description = string.Join('\n', lines.Skip(1));
        var documentss = await panelManager.GetDocumentsFromPanel(panel.PanelId);

        return View(new ProjectPaginaDto
        {
            PanelId = panel.PanelId,
            Title = title,
            Description = description,
            Documents = documentss.Select(d => new DocumentViewModel
            {
                Title = d.Title,
                Content = documentProcessor
                    .ProcessDocument(d.Data, d.FileType ?? throw new InvalidOperationException(), false).GetAwaiter()
                    .GetResult()
            })
        });
    }
}