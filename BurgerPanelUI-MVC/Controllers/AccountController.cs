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
            $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Welkom bij het Burgerpanel</title>
</head>
<body style=""margin:0; padding:20px; font-family:Arial, sans-serif; background-color:#f9f9f9;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f9f9f9;"">
    <tr>
      <td align=""center"">
        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff; border-radius:8px; overflow:hidden; box-shadow:0 2px 6px rgba(0,0,0,0.1);"">
          <!-- Header -->
          <tr>
            <td style=""background-color:#28a745; padding:20px; text-align:center; color:#ffffff;"">
              <h1 style=""margin:0; font-size:22px;"">Welkom bij het Burgerpanel</h1>
            </td>
          </tr>

          <!-- Body -->
          <tr>
            <td style=""padding:30px; color:#333333; line-height:1.5;"">
              <p>Geachte <strong>{viewModel.Voornaam}</strong>,</p>

              <p>
                Hartelijk dank voor uw aanmelding voor het burgerpanel.
                Uw account is succesvol aangemaakt.
              </p>

              <p>
                <strong>Uw inloggegevens:</strong><br>
                Gebruikersnaam: <code>{viewModel.Email}</code><br>
                Wachtwoord: <code>{viewModel.Code}t&</code>
              </p>

              <p style=""color:#d9534f; font-weight:bold;"">
                Let op: deze gegevens zijn persoonlijk en vertrouwelijk.
              </p>

              <p>
                Op een later moment nemen wij contact met u op als u geselecteerd wordt
                om deel te nemen aan het panel. Tot die tijd hoeft u verder niets te doen.
              </p>

              <p style=""margin-top:30px;"">
                Met vriendelijke groet,<br>
                Het Burgerpanelteam<br>
                <em>[Naam organisatie]</em>
              </p>
            </td>
          </tr>

          <!-- Footer -->
          <tr>
            <td style=""background-color:#f1f1f1; padding:15px; text-align:center;
                       font-size:12px; color:#777777;"">
              © {DateTime.Now.Year} [Naam organisatie]. Alle rechten voorbehouden.
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>");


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