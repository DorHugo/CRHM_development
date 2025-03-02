using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.User;

public sealed class PanelLidRole : Roles
{
    public PanelLidRole(string uniqueCode) : base("PanelLid")
    {
        UniqueCode = uniqueCode;
    }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please Enter your unique code")]
    public string UniqueCode { get; set; }
}