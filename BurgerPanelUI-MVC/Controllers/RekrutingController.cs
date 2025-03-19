using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Views.Rekruting;

public class RekrutingController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    

    public RekrutingController(IRecruitmentManager recruitmentManager, IPanelManager panelManager)
    {
        _recruitmentManager = recruitmentManager;
    }

    public async Task<IActionResult> Rekruting()
    {
        
        var recruitment = _recruitmentManager.GetRecruitment();
        
        return View(recruitment);
    }

    
}