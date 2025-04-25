using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.User;

public sealed class PanelLidRole : Roles
{
    public PanelLidRole() : base("PanelLid")
    {
    }
    
}