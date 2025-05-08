using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("{tenant}/api/[controller]")]
public class AccountsController : Controller
{
    private readonly ICodeManager _codeManager;
    private readonly IQuestionManager _questionManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IOptionManager _optionManager;
    private readonly UserManager _userManager;

    public AccountsController(IRecruitmentManager recruitmentManager, UserManager userManager,
        IQuestionManager questionManager, ICodeManager codeManager, IOptionManager optionManager)
    {
        _recruitmentManager = recruitmentManager;
        _userManager = userManager;
        _questionManager = questionManager;
        _codeManager = codeManager;
        _optionManager = optionManager;
    }

    [HttpPost("LoginWithCode/{code}")]
    public async Task<IActionResult> LoginWithCode(string code)
    {
        try
        {
            var recruitment = _recruitmentManager.GetRecruitmentFromCode(code);
            var codeResult = await _codeManager.GetCodeByCodeString(code);

            if (codeResult is { SignedUp: true }) return Forbid();

            if (recruitment == null)
                return NotFound(new
                {
                    Type = "InvalidCode",
                    Message = "Ongeldige toegangscode"
                });

            var tenant = HttpContext.GetRouteValue("tenant")?.ToString();

            return Json(new
            {
                RedirectUrl = Url.Action("SignUpPanelLid", "Accounts", new { tenant, code })
            });
        }
        catch (Exception ex)
        {
            // ignored
        }

        var tenantValue = HttpContext.GetRouteValue("tenant")?.ToString();
        var redirectUrl = Url.Action("SignUpPanelLid", "Accounts", new { tenant = tenantValue, code }, Request.Scheme);
        return Ok(new { redirectUrl });
    }
    [HttpGet("SignUpPanelLid")]
    public async Task<ViewResult> SignUpPanelLid(string code)
    {
        //TODO : ZORGEN DAT JE HET GESLACHT KAN MEEGEVEN VAN HUN QUESTION GROUP

        var g = await _recruitmentManager.GetRecruitmentFromCode(code);
        if (g == null) return View();

        var login = new LogInDto()
        {
            Code = code,
            recruitmentId = g.RecruitmentId.ToString(),
            Gemeente = g.Gemeente,
            PanelTopic = g.Panel.Topic,
        };
        return View(login);
    }

    [HttpGet("GetExtraQuestions/{recruitmentId}")]
    public Task<IActionResult> GetExtraQuestions(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid guid))
        {
            return Task.FromResult<IActionResult>(BadRequest());
        }

        var extraQuestion = _questionManager.GetExtraQuestionFromRecruitmentId(guid);
        if (extraQuestion == null)
        {
            return Task.FromResult<IActionResult>(NoContent());
        }

        return Task.FromResult<IActionResult>(Ok(extraQuestion.Questions.Select(dq => new ExtraQuestionDto
        {
            Text = dq.QuestionText,
            Id = dq.QuestionId.ToString(),
            Options = dq.Options.Select(o => new ExtraOptionsDto()
            {
                Id = o.OptionId.ToString(),
                Text = o.OptionText,
            }).ToList()
        })));
    }


    [HttpPost("AanmakenUser")]
    public async Task<IActionResult> AanmakenUser(GegevensDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest("Model is not valid");

        var code = await _codeManager.GetCodeByCodeString(dto.Code);
        if (code == null) return BadRequest();

        code.SignedUp = true;
        code.Participating = dto.Meedoen;
        await _codeManager.ChangeAsync(code);

        if (!dto.Meedoen) return Ok();

        DateOnly.TryParse(dto.Geboortedatum, out DateOnly date);
        var result = await _userManager.CreateAsync(
            new UserClass
            {
                Email = dto.Email, EmailConfirmed = true, UserName = dto.Email, BirthDate = date,
                PersonalCode = dto.Code
            },
            $"{dto.Code}t&");
        if (!result.Succeeded) return BadRequest(result.Errors);

        dto.ExtraQuestionsAntwoorden.ForEach(answer => _questionManager.AddNewUsedQuestion(new UsedQuestion()
        {
            Option = _optionManager.GetByIdAsync(answer.OptionId).GetAwaiter().GetResult(),
            Question = _questionManager.GetByIdAsync(answer.QuestionId).GetAwaiter().GetResult(),
            User = _userManager.GetUserAsync(User).GetAwaiter().GetResult(),
            QuestionGroup = _questionManager.GetExtraQuestionFromRecruitmentId(dto.RecruitmentId)
        }));
       

        return Ok();
    }

    [HttpGet("qrcode/{QrCode}")]
    public async Task<IActionResult> GetQrcode(string QrCode)
    {
        var qrCode = _userManager.GenerateQrCode(QrCode);

        return File(qrCode, "image/png");
    }
}