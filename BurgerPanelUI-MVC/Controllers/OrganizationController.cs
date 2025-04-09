using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]")]
public class OrganizationController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IOrganizationManager _organizationManager;
    private readonly IPanelManager _panelManager;

    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager, IPanelManager panelManager)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
    }
    
    [Route("Loting")]
    public ViewResult Loting()
    {
        var recruitment = _recruitmentManager.GetRecruitment();
        return View(recruitment);
    }
    //TODO further implement this
    /*
    public async Task<ViewResult> Loting()
    {
        if (User.Identity is { Name: not null })
        {
            var user = await _userManager.FindByNameWithOrganizationAsync(User.Identity.Name);

            return View(user);
        }
    }*/
    [Route("finalSubmit")]
    public ViewResult finalSubmit(Recruitment recruitment)
    {
        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment);
        return View();
    }
    
    [Route("Rekruting")]
    public async Task<IActionResult> Rekruting()
    {
        var recruitment = _recruitmentManager.GetRecruitment();
        return View(recruitment);
    }

    [Route("Codes/{code}")]
    public IActionResult Codes(string code)
    {
        ViewBag.code = code;
        return View();
    }
    
    [Route("Dashboard")]
    public ViewResult Dashboard()
    {
        return View();
    }
    
    [Route("Verslagen")]
    public async Task<ViewResult> Verslagen()
    {
        var documenten = _organizationManager.GetAllDocuments();
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();

        return View(documenten);
    }

    [Route("Verslagen/{id}")]
    public ViewResult VerslagDetails(Guid id)
    {
        var doc = _organizationManager.GetDocumentById(id);
        return View(doc);
    }
}