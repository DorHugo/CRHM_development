using BurgerPanelBL.ManagerInterfaces;

namespace BurgerPanelUI_MVC.Controllers;

public class PanelManagementController
{
    private readonly IFacilitationManager _facilitationManager;

    public PanelManagementController(IFacilitationManager facilitationManager)
    {
        _facilitationManager = facilitationManager;
    }
    
    
    
    
}