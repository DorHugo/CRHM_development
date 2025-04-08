using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models;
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
    private readonly IFacilitationManager _facilitationManager;

    public OrganizationController(IRecruitmentManager recruitmentManager, IOrganizationManager organizationManager, IPanelManager panelManager, IFacilitationManager facilitationManager)
    {
        _recruitmentManager = recruitmentManager;
        _organizationManager = organizationManager;
        _panelManager = panelManager;
        _facilitationManager = facilitationManager;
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

    [Route("Codes")]
    public ViewResult Codes()
    {
        ViewBag.code = _recruitmentManager.GetRecruitment().RecruitmentId;
        return View();
    }
    
    [Route("ForceLoting")]
    public ViewResult ForceLoting(string code)
    {
        ViewBag.code = code;
        return View();
    }

    
    [Route("Verslagen")]
    public async Task<ViewResult> Verslagen()
    {
        var documenten = _organizationManager.GetAllDocuments();
        ViewBag.Panels = await _panelManager.GetAllAsync().ToListAsync();

        return View(documenten);
    }
    [Route("Dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var totalAdviezen = _organizationManager.GetAllDocuments().Count();
        var actievePanels = await _panelManager.GetAllAsync().CountAsync();
        var laatsteFacilitation = await _facilitationManager.GetAllAsync().LastAsync();

        var model = new DashboardViewModel
        {
            AantalAdviezen = totalAdviezen,
            ActievePanels = actievePanels,
            LaatsteFacilitation = laatsteFacilitation,
        };
        return View(model);
    }
}