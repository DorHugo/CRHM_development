using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Identity;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize]
[Route("{tenant}/[controller]")]
public class AccountController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly ICodeManager _codeManager;
    private readonly IQuestionManager _questionManager;
    private readonly UserManager _userManager;
    private readonly IOptionManager _optionManager;

    public AccountController(IRecruitmentManager recruitmentManager, ICodeManager codeManager, IQuestionManager questionManager, UserManager userManager, IOptionManager optionManager)
    {
        _recruitmentManager = recruitmentManager;
        _codeManager = codeManager;
        _questionManager = questionManager;
        _userManager = userManager;
        _optionManager = optionManager;
    }

    [Route("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View();
    }
    

    
    [Route("SignUpPanelLid")]
    [Route("SignUpPanelLid/{code}")]
    public IActionResult SignUpPanelLid(string code)
    {
        var codeResult =  _codeManager.GetCodeByCodeString(code).GetAwaiter().GetResult();

        if (codeResult is null) 
            return RedirectToAction("LoginWithCode");
            
        if (codeResult.SignedUp) 
            return RedirectToAction("LoginWithCode");

        var recruitment = _recruitmentManager.GetRecruitmentFromCode(code).GetAwaiter().GetResult();
        
        if (recruitment == null)
            return RedirectToAction("LoginWithCode");

        var geslacht = _questionManager.GetGeslachtFromQuestinGroup(recruitment.DefaultQuestionsGroups.Single(q => q.isLotingGroup));

        var signUpModel = new SignupViewModel()
        {
            Code = code,
            RecruitmentId = recruitment.RecruitmentId.ToString(),
            Gemeente = recruitment.Gemeente,
            PanelTopic = recruitment.Panel?.Topic,
            Geslacht = geslacht ?? "Geen Geslacht Gespecifieert",
            ExtraQuestions = recruitment.ExtraQuestions
        };
        
        return View(signUpModel);
    }
    
    [Route("AanmakenUser")]
    public async Task<IActionResult> AanmakenUser(SignupViewModel viewModel)
    {

        var code = await _codeManager.GetCodeByCodeString(viewModel.Code);
        if (code == null) return BadRequest();

        code.SignedUp = true;
        code.Participating = viewModel.WantsToSignup;
        await _codeManager.ChangeAsync(code);

        if (!viewModel.WantsToSignup) return Ok();

        DateOnly.TryParse(viewModel.BirthDate, out DateOnly date);
        var result = await _userManager.CreateAsync(
            new UserClass
            {
                Email = viewModel.Email, EmailConfirmed = true, UserName = viewModel.Email, BirthDate = date,
                PersonalCode = viewModel.Code
            },
            $"{viewModel.Code}t&");
        if (!result.Succeeded) return BadRequest(result.Errors);

        var recruitment = _recruitmentManager.GetRecruitmentFromCode(viewModel.Code).GetAwaiter().GetResult();

        if(recruitment == null) return BadRequest();
        
        viewModel.ExtraQuestionsAntwoorden?.ForEach(answer => _questionManager.AddNewUsedQuestion(new UsedQuestion()
        {
            Option = _optionManager.GetByIdAsync(answer.OptionId).GetAwaiter().GetResult(),
            Question = _questionManager.GetByIdAsync(answer.QuestionId).GetAwaiter().GetResult(),
            User = _userManager.GetUserAsync(User).GetAwaiter().GetResult(),
            QuestionGroup = _questionManager.GetExtraQuestionFromRecruitmentId(recruitment.RecruitmentId)
        }));
       

        return RedirectToAction("Privacy","Home");
    }
    
    [Route("QrCode/{qrCode}")]
    public ViewResult QrCode(string qrCode)
    {
        return View("QrCode",qrCode);
    }

    [Route("DownloadQrCode/{qrCode}")]
    public IActionResult DownloadQrCode(string qrCode)
    {
        var qrCodeBytes = _userManager.GenerateQrCode(qrCode);

        return File(qrCodeBytes, "image/png", $"{qrCode}.png");
    }

    
}