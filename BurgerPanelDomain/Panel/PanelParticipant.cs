using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Panel;

public class PanelParticipant
{
    public PanelParticipant(bool isAnonymous, UserClass user, PanelClass panel)
    {
        IsAnonymous = isAnonymous;
        User = user;
        Panel = panel;
    }

    public PanelParticipant(bool isAnonymous)
    {
        IsAnonymous = isAnonymous;
    }

    public bool IsAnonymous { get; set; }

    [Key] [Required] public UserClass User { get; set; }

    [Key] [Required] public PanelClass Panel { get; set; }
}