using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
public class AccountController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly ICodeManager _codeManager;
    private readonly IQuestionManager _questionManager;

    public AccountController(IRecruitmentManager recruitmentManager, ICodeManager codeManager, IQuestionManager questionManager)
    {
        _recruitmentManager = recruitmentManager;
        _codeManager = codeManager;
        _questionManager = questionManager;
    }

    [Route("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View();
    }
    
    [Route("SignUpPanelLid")]
    public IActionResult SignUpPanelLid(string code)
    {
        var codeResult =  _codeManager.GetCodeByCodeString(code).GetAwaiter().GetResult();

        if (codeResult is null) 
            return NotFound();
            
        if (codeResult.SignedUp) 
            return Forbid();

        var recruitment = _recruitmentManager.GetRecruitmentFromCode(code).GetAwaiter().GetResult();
        
        if (recruitment == null)
            return NotFound();

        var geslacht = _questionManager.GetGeslachtFromQuestinGroup(recruitment.DefaultQuestionsGroups.Single(q => q.isLotingGroup));
        
        var login = new LogInDto()
        {
            Code = code,
            RecruitmentId = recruitment.RecruitmentId.ToString(),
            Gemeente = recruitment.Gemeente,
            PanelTopic = recruitment.Panel?.Topic,
            Geslacht = geslacht ?? "Geen Geslacht Gespecifieert",
            ExtraQuestions = recruitment.ExtraQuestions
            
        };
        return View(login);
    }
    
    
}