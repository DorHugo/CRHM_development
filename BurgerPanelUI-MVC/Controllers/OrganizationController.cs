using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]")]
public class OrganizationController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;

    public OrganizationController(IRecruitmentManager recruitmentManager)
    {
        _recruitmentManager = recruitmentManager;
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
    public ViewResult Verslagen()
    {
        return View();
    }
}