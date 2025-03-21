using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Views.Rekruting;

public class RekrutingController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionManager _questionManager;


    public RekrutingController(IRecruitmentManager recruitmentManager, IQuestionManager questionManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionManager = questionManager;
    }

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

    
}