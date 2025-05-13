using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class MyPanelsViewModel
{
    public IEnumerable<PanelClass> PanelClasses { get; set; }
    public string OrganizationId { get; set; }
    public string OrganizationName { get; set; }
}