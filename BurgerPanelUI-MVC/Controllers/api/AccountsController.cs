using BurgerPanelBL;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : Controller
{
    private readonly ICodeManager _codeManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionManager _questionManager;
    private readonly UserManager _userManager;
    private readonly IManager<Option> _optionManager;

    
    public AccountsController(IRecruitmentManager recruitmentManager, UserManager userManager, IQuestionManager questionManager, ICodeManager codeManager, IManager<Option> optionManager)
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

            return Json(new
            {
                RedirectUrl = Url.Action("SignUpPanelLid", new { code })
            });
        }
        catch (Exception ex)
        {
            //IGNORE
        }

        var redirectUrl = Url.Action("SignUpPanelLid", "Accounts", new { code = code }, Request.Scheme);
        return Ok(new { redirectUrl = redirectUrl });
    }

    [HttpGet("SignUpPanelLid")]
    public async Task<ViewResult> SignUpPanelLid(string code)
    {
        //TODO : ZORGEN DAT JE HET GESLACHT KAN MEEGEVEN VAN HUN QUESTION GROUP

        var g =  await _recruitmentManager.GetRecruitmentFromCode(code);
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

    [HttpGet("/LoginWithCode/")]
    public ViewResult LoginWithCode()
    {
        return View();
    }

    [HttpGet("GetExtraQuestions/{recruitmentId}")]
    public Task<IActionResult> GetExtraQuestions(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid guid))
        {
            return Task.FromResult<IActionResult>(BadRequest());
        }

        var extraQuestion =  _questionManager.GetExtraQuestionFromRecruitmentId(guid);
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
        var user = new UserClass
        {
            Email = dto.Email, EmailConfirmed = true, UserName = dto.Email, BirthDate = date, PersonalCode = dto.Code
        };

        var result = await _userManager.CreateAsync(user,$"{dto.Code}t&");
        if (!result.Succeeded) return BadRequest(result.Errors);

        dto.ExtraQuestionsAntwoorden.ForEach(answer => _questionManager.AddNewUsedQuestion(new UsedQuestion()
        {
            Option = _optionManager.GetByIdAsync(answer.OptionId).GetAwaiter().GetResult(),
            Question = _questionManager.GetByIdAsync(answer.QuestionId).GetAwaiter().GetResult(),
            User = _userManager.GetUserById(user.Id),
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