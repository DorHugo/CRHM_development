using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Views.Rekruting;

public class RekrutingController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;


    public RekrutingController(IRecruitmentManager recruitmentManager, IQuestionGroupManager questionGroupManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
    }

    public async Task<IActionResult> Rekruting()
    {
        
        var recruitment = _recruitmentManager.GetRecruitment();//TODO : dit met recruitmentid verandere van de ingelogde user
        
        return View(recruitment);
    }

    [Route("Codes/{code}")]
    public IActionResult Codes(string code)
    {
        ViewBag.code = code;
        return View();
    }

    
}