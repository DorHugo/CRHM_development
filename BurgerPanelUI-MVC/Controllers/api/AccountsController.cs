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
    private readonly IOptionManager _optionManager;
    private readonly UserManager _userManager;

    public AccountsController(UserManager userManager,
        IQuestionManager questionManager, ICodeManager codeManager, IOptionManager optionManager)
    {
        _userManager = userManager;
        _questionManager = questionManager;
        _codeManager = codeManager;
        _optionManager = optionManager;
    }
    


    

    [HttpGet("qrcode/{qrCode}")]
    public IActionResult GetQrcode(string qrCode)
    {
        var qrCodeBytes = _userManager.GenerateQrCode(qrCode);

        return File(qrCodeBytes, "image/png");
    }
    
}