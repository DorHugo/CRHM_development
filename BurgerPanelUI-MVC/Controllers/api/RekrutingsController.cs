using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers.api;

public class RekrutingsController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public RekrutingsController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public async Task<IActionResult> MakeExtraQuestion()
    {
        return View();
    }
}