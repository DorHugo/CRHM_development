using BurgerPanelBL.ManagerInterfaces;

namespace BurgerPanelUI_MVC.Controllers.api;

public class PanelManagementController
{
    private readonly IFacilitationManager _facilitationManager;

    public PanelManagementController(IFacilitationManager facilitationManager)
    {
        _facilitationManager = facilitationManager;
    }
    
    
    
    
}