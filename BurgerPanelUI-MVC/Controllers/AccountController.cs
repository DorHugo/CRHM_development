using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("[controller]")]
public class AccountController : Controller
{
    private readonly UserManager _userManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly ICodeManager _codeManager;
    private readonly IQuestionManager _questionManager;

    public AccountController(UserManager userManager, IRecruitmentManager recruitmentManager, ICodeManager codeManager, IQuestionManager questionManager)
    {
        _userManager = userManager;
        _recruitmentManager = recruitmentManager;
        _codeManager = codeManager;
        _questionManager = questionManager;
    }

    [Route("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View();
    }
    
    [Route("LoginWithCode/{code}")]
    public async Task<IActionResult> LoginWithCode(string code)
    {
  
            var codeResult = await _codeManager.GetCodeByCodeString(code);

            if (codeResult is null) 
                return NotFound();
            
            if (codeResult.SignedUp) 
                return Forbid();

            return RedirectToAction("SignUpPanelLid",new {code = code});
    }
    
    [Route("SignUpPanelLid")]
    public ViewResult SignUpPanelLid(string code)
    {

        var recruitment = _recruitmentManager.GetRecruitmentFromCode(code).GetAwaiter().GetResult();
        if (recruitment == null) return View();

        var geslacht = _questionManager.GetGeslachtFromQuestinGroup(recruitment.DefaultQuestionsGroups.First());
        
        var login = new LogInDto()
        {
            Code = code,
            recruitmentId = recruitment.RecruitmentId.ToString(),
            Gemeente = recruitment.Gemeente,
            PanelTopic = recruitment.Panel?.Topic,
            geslacht = geslacht ?? "Geen Geslacht Gespecifieert"
        };
        return View(login);
    }

    
}