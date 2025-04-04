using BurgerPanelBL.ManagerInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;



[Authorize]
[Route("[controller]")]
public class PanelManagementController : Controller
{
    private readonly IFacilitationManager _facilitationManager;

    public PanelManagementController(IFacilitationManager facilitationManager)
    {
        _facilitationManager = facilitationManager;
    }
    
    [Route("Index")]
    public ViewResult Index()
    {
        ViewBag.OrganizationId = "00000000-0000-0000-0000-000000000001";
        var facilitations = _facilitationManager.GetAllAsync();
        return View(facilitations);
    }
}