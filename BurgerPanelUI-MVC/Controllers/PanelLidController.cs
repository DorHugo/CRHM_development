using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]/")]
public class PanelLidController : Controller
{
    private readonly ILogger<PanelLidController> _logger;
    private readonly UserManager _userManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;
    private readonly DocumentProcessor _documentProcessor;

    public PanelLidController(UserManager userManager, IOrganizationManager organizationManager, IPanelManager panelManager, DocumentProcessor documentProcessor, ILogger<PanelLidController> logger)
    {
        _userManager = userManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _documentProcessor = documentProcessor;
        _logger = logger;
    }

    [Route("Enquete")]
    public ViewResult Enquete()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var panel = _panelManager.GetPanelFromPanelLidByUser(user);
        
        return View(panel.Enquete);
    }

    [Route("ProjectPagina")]
    public ViewResult ProjectPagina()
    {
        var user = _userManager.GetUserAsync(User).GetAwaiter().GetResult();
        var panel = _panelManager.GetPanelFromPanelLidByUser(user);
        
        var projectPagina = _panelManager.GetProjectPaginaDocumentFromPanelId(panel.PanelId);
        
        var content = _documentProcessor.ProcessDocument(projectPagina.Data,projectPagina.FileType,false).GetAwaiter().GetResult();
        var lines = content.Split('\n');
        var title = lines[0];
        var description = string.Join('\n', lines.Skip(1)); 
        var documentss = _panelManager.GetDocumentsFromPanel(panel.PanelId);

        return View(new ProjectPaginaDto
        {
            PanelId = panel.PanelId,
            Title = title,
            Description = description,
            Documents = documentss.Select(d => new DocumentViewModel
            {
                Title = d.Title,
                Content = _documentProcessor.ProcessDocument(d.Data, d.FileType,false).GetAwaiter().GetResult()
            })        
        });
    }
}