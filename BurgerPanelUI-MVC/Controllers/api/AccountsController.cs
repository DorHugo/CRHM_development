using BurgerPanelBL;
using BurgerPanelBL.ManagerImplementations;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : Controller
{
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly UserManager _userManager;
    private readonly ICodeManager _codeManager;


    public AccountsController(IRecruitmentManager recruitmentManager, IQuestionGroupManager questionGroupManager,
        UserManager userManager, ICodeManager codeManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
        _userManager = userManager;
        _codeManager = codeManager;
    }

    [HttpPost("LoginWithCode/{code}")]
    public IActionResult LoginWithCode(string code)
    {
        try
        {
            var recruitment = _recruitmentManager.GetRecruitmentFromCode(code);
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
    public ViewResult SignUpPanelLid(string code)
    {
        //TODO : ZORGEN DAT JE HET GESLACHT KAN MEEGEVEN VAN HUN QUESTION GROUP

        var g = _recruitmentManager.GetRecruitmentFromCode(code);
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
    public async Task<IActionResult> GetExtraQuestions(string recruitmentId)
    {
        if (!Guid.TryParse(recruitmentId, out Guid guid))
        {
            return BadRequest();
        }

        var extraQuestion = _questionGroupManager.GetExtraQuestionFromRecruitmentId(guid);

        return Ok(extraQuestion.Questions.Select(dq => new ExtraQuestionDto()
        {
            Text = dq.QuestionText,
            Id = dq.QuestionId.ToString(),
            Options = dq.Options.Select(o => new ExtraOptionsDto()
            {
                Id = o.OptionId.ToString(),
                Text = o.OptionText,
            }).ToList()
        }));
    }


    [HttpPost("AanmakenUser")]
    public async Task<IActionResult> AanmakenUser(GegevensDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest("Model is not valid");

        if (!dto.Meedoen) return Ok();
        
        DateOnly.TryParse(dto.Geboortedatum, out DateOnly date);
        await _userManager.CreateAsync(
            new UserClass { Email = dto.Email, UserName = $"{dto.Voornaam} {dto.Achternaam}", BirthDate = date },
            dto.Code);
        Dictionary<string, string> answers = new Dictionary<string, string>();
        dto.ExtraQuestionsAntwoorden.ForEach(answer => answers.Add(answer.QuestionId, answer.OptionId));
        _questionGroupManager.AddAnswersTooExtraQuestion(
            await _userManager.FindByNameAsync($"{dto.Voornaam} {dto.Achternaam}") ??
            throw new Exception("Something went wrong with saving the answers"), answers);

        return Ok();
    }

    [HttpGet("qrcode/{QrCode}")]
    public async Task<IActionResult> GetQrcode(string QrCode)
    {
        var qrCode = _userManager.GenerateQrCode(QrCode);

        return File(qrCode, "image/png");
    }
}