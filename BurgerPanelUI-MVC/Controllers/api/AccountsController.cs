using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace BurgerPanelUI_MVC.Controllers.api;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : Controller
{
    private readonly IRecruitmentManager _recruitmentManager;
    private readonly IQuestionGroupManager _questionGroupManager;
    private readonly UserManager _userManager;


    public AccountsController(IRecruitmentManager recruitmentManager,IQuestionGroupManager questionGroupManager, UserManager userManager)
    {
        _recruitmentManager = recruitmentManager;
        _questionGroupManager = questionGroupManager;
        _userManager = userManager;
    }

    [HttpPost("LoginWithCode/{code}")]
    public async Task<IActionResult> LoginWithCodeAsync(string code)
    {
        var recruitment = _recruitmentManager.GetRecruitmentFromCode(code);

        if (recruitment == null)
        {
            return BadRequest("Invalid code");
        }


        var redirectUrl = Url.Action("SignUpPanelLid", "Accounts", new { code = code }, Request.Scheme);
        return Ok(new { redirectUrl = redirectUrl });
    }
    
    [HttpGet("SignUpPanelLid")]
    public ViewResult SignUpPanelLid(string code)
    {
        var g = _recruitmentManager.GetRecruitmentFromCode(code);
        var login = new LogInDto()
        {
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
        if (Guid.TryParse(recruitmentId, out Guid guid))
        {
            return BadRequest();
        }

        var extraQuestion = _recruitmentManager.GetExtraQuestionFromRecruitmentId(guid);
        
        return Ok();
        
    }
    [Route("/extraVragen")]
    public IActionResult ExtraVragen()
    {
        var qrCode = _userManager.GenerateQrCode("Test56");

        return File(qrCode, "image/png");
    }
}