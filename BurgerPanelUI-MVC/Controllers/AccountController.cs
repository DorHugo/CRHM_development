using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BurgerPanelUI_MVC.Models;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BurgerPanelUI_MVC.Controllers;

[Route("{tenant}/[controller]")]
public class AccountController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly ICodeManager _codeManager;
    private readonly IQuestionManager _questionManager;
    private readonly UserManager _userManager;
    private readonly IOptionManager _optionManager;
    private readonly IEmailSender _mailSender;

    public AccountController(IRecruitmentManager recruitmentManager, ICodeManager codeManager, IQuestionManager questionManager, UserManager userManager, IOptionManager optionManager, IEmailSender mailSender1)
    {
        _recruitmentManager = recruitmentManager;
        _codeManager = codeManager;
        _questionManager = questionManager;
        _userManager = userManager;
        _optionManager = optionManager;
        _mailSender = mailSender1;
    }

    [Route("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View();
    }
    
    [HttpGet("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View("../Accounts/LoginWithCode");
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
        if (code == null) return RedirectToAction("LoginWithCode");

        code.SignedUp = true;
        code.Participating = viewModel.WantsToSignup;
        await _codeManager.ChangeAsync(code);

        if (!viewModel.WantsToSignup) return RedirectToAction("Index","Home");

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

        await _mailSender.SendEmailAsync(viewModel.Email, "Bevestiging van uw aanmelding – Burgerpanel", 
    $"Geachte {viewModel.Voornaam},\n\nHartelijk dank voor uw aanmelding voor het burgerpanel.\n\nUw account is succesvol aangemaakt. U kunt inloggen met de volgende gegevens:\n\nGebruikersnaam: {viewModel.Email}\nWachtwoord: {viewModel.Code}t&\n\nLet op: deze gegevens zijn persoonlijk en vertrouwelijk.\n\nOp een later moment nemen wij contact met u op als u geselecteerd wordt om deel te nemen aan het panel. Tot die tijd hoeft u verder niets te doen.\n\nMet vriendelijke groet,\nHet Burgerpanelteam\n[Naam organisatie]");
       

        return RedirectToAction("Index","Home");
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