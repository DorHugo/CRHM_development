using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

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
        var recruitment = _recruitmentManager.GetRecruitment();//TODO : dit met recruitmentid verandere van de ingelogde user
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
    
    [Route("Recruitment")]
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
}