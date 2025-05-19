using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Route("{tenant}/[controller]")]
public class AccountController(
    IRecruitmentManager recruitmentManager,
    ICodeManager codeManager,
    IQuestionManager questionManager,
    UserManager userManager,
    IOptionManager optionManager,
    IEmailSender mailSender1)
    : Controller
{
    [Route("LoginWithCode")]
    public ViewResult LoginWithCode()
    {
        return View();
    }


    [Route("SignUpPanelLid")]
    [Route("SignUpPanelLid/{code}")]
    public IActionResult SignUpPanelLid(string code)
    {
        var codeResult = codeManager.GetCodeByCodeString(code).GetAwaiter().GetResult();

        if (codeResult is null)
            return RedirectToAction("LoginWithCode");

        if (codeResult.SignedUp)
            return RedirectToAction("LoginWithCode");

        var recruitment = recruitmentManager.GetRecruitmentFromCode(code).GetAwaiter().GetResult();

        if (recruitment == null)
            return RedirectToAction("LoginWithCode");

        var gender =
            questionManager.GetGenderFromQuestionGroup(
                recruitment.DefaultQuestionsGroups.Single(q => q.isLotingGroup));

        var signUpModel = new SignupViewModel
        {
            Code = code,
            RecruitmentId = recruitment.RecruitmentId.ToString(),
            Gemeente = recruitment.Gemeente,
            PanelTopic = recruitment.Panel?.Topic,
            Geslacht = gender ?? "Geen Geslacht Gespecifieerd",
            ExtraQuestions = recruitment.ExtraQuestions
        };

        return View(signUpModel);
    }

    [Route("CreateUser")]
    [Authorize]
    public async Task<IActionResult> CreateUser(SignupViewModel viewModel)
    {
        if (viewModel.Code == null || viewModel.Email == null)
        {
            return RedirectToAction("LoginWithCode");
        }
        var code = await codeManager.GetCodeByCodeString(viewModel.Code);
        if (code == null) return RedirectToAction("LoginWithCode");

        code.SignedUp = true;
        code.Participating = viewModel.WantsToSignup;
        await codeManager.ChangeAsync(code);

        if (!viewModel.WantsToSignup) return RedirectToAction("Index", "Home");

        DateOnly.TryParse(viewModel.BirthDate, out var date);
        var result = await userManager.CreateAsync(
            new UserClass
            {
                Email = viewModel.Email, EmailConfirmed = true, UserName = viewModel.Email, BirthDate = date,
                PersonalCode = viewModel.Code
            },
            $"{viewModel.Code}t&");
        if (!result.Succeeded) return BadRequest(result.Errors);

        var recruitment = recruitmentManager.GetRecruitmentFromCode(viewModel.Code).GetAwaiter().GetResult();

        if (recruitment == null) return BadRequest();

        viewModel.ExtraQuestionsAntwoorden?.ForEach(answer => questionManager.AddNewUsedQuestionAsync(
            questionManager.GetExtraQuestionFromRecruitmentId(recruitment.RecruitmentId).GetAwaiter().GetResult(),
            questionManager.GetByIdAsync(answer.QuestionId).GetAwaiter().GetResult(),
            optionManager.GetByIdAsync(answer.OptionId).GetAwaiter().GetResult(),
            userManager.GetUserAsync(User).GetAwaiter().GetResult() ?? throw new InvalidOperationException()
        ));
        
        await mailSender1.SendEmailAsync(viewModel.Email, "Bevestiging van uw aanmelding – Burgerpanel",
            $"Geachte {viewModel.Voornaam},\n\nHartelijk dank voor uw aanmelding voor het burgerpanel.\n\nUw account is succesvol aangemaakt. U kunt inloggen met de volgende gegevens:\n\nGebruikersnaam: {viewModel.Email}\nWachtwoord: {viewModel.Code}t&\n\nLet op: deze gegevens zijn persoonlijk en vertrouwelijk.\n\nOp een later moment nemen wij contact met u op als u geselecteerd wordt om deel te nemen aan het panel. Tot die tijd hoeft u verder niets te doen.\n\nMet vriendelijke groet,\nHet Burgerpanelteam\n[Naam organisatie]");


        return RedirectToAction("Index", "Home");
    }

    [Route("QrCode/{qrCode}")]
    public ViewResult QrCode(string qrCode)
    {
        return View("QrCode", qrCode);
    }

    [Route("DownloadQrCode/{qrCode}")]
    public IActionResult DownloadQrCode(string qrCode)
    {
        var qrCodeBytes = userManager.GenerateQrCode(qrCode);

        return File(qrCodeBytes, "image/png", $"{qrCode}.png");
    }
}