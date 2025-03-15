

using BurgerPanelBL;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;
[ApiController]
[Route("api/Rekrutings")]
public class RekrutingsController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SignInManager<UserClass> _signInManager;
    private readonly UserManager _userManager;

    public RekrutingsController(ILogger<HomeController> logger, BurgerPanelDbContext burgerPanelDbContext,
        SignInManager<UserClass> signInManager,IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _userManager = new UserManager(burgerPanelDbContext, httpContextAccessor);
        _signInManager = signInManager;
    }

    [HttpPost("newQuestion")]
    public ActionResult<Question> newQuestion(List<QuestionDto>? questions)
    {
        if (questions == null)
        {
            return BadRequest();
        }
        return Ok();
    }
}