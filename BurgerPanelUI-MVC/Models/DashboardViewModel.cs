using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class DashboardViewModel
{
    public PanelClass Panel { get; set; }
    public IEnumerable<PhaseToDoItems> PhaseToDoItems { get; set; }
    public PanelPhase CurrentPhase { get; set; }
}