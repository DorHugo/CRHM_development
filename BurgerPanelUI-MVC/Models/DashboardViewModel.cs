using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class DashboardViewModel
{
    public int AantalAdviezen { get; set; }
    public int ActievePanels { get; set; }
    public Facilitation LaatsteFacilitation { get; set; }
}
