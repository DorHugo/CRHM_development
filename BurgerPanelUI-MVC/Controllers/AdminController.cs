using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize(Roles = "Admin")]
[Route("{tenant}/[controller]")]
public class AdminController : Controller
{
    private readonly IOrganizationManager _organizationManager;

    public AdminController(IOrganizationManager organizationManager)
    {
        _organizationManager = organizationManager;
    }
    
    [HttpGet]
    [HttpGet("Questionnaire")]
    public ViewResult Questionnaire()
    {
        var questions = _organizationManager.GetOrganizationQuestionsWithOptions().GetAwaiter().GetResult();
        return View(questions.ToList());
    }
}