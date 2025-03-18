using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

public class LotingController : Controller
{
    public LotingController()
    {
    }

    public ViewResult Loting()
    {
        return View();
    }

    public ViewResult finalSubmit()
    {
        var komhier = 0;
        return View();
    }
}