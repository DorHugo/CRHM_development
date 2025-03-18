using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
public class LotingController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly UserManager _userManager;

    public LotingController(IRecruitmentManager recruitmentManager, UserManager userManager)
    {
        _recruitmentManager = recruitmentManager;
        _userManager = userManager;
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

    public ViewResult finalSubmit(Recruitment recruitment)
    {
        _recruitmentManager.SendMailsTooSelectedParticipants(recruitment);
        return View();
    }
}