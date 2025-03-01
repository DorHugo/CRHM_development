using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.User;

public sealed class PanelLidRole : Roles
{
    public PanelLidRole(string uniqueCode)
    {
        Id = Guid.NewGuid().ToString();
        UniqueCode = uniqueCode;
    }

    public PanelLidRole(string uniqueCode, string id)
    {
        Id = id;
        UniqueCode = uniqueCode;
    }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please Enter your unique code")]
    public string UniqueCode { get; set; }
}