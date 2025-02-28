using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.User;

public class PanelLidRole : Roles
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please Enter your unique code")]
    public string UniqueCode { get; set; }

    public PanelLidRole(string uniqueCode)
    {
        Id = Guid.NewGuid();
        UniqueCode = uniqueCode;
    }

    public PanelLidRole(string uniqueCode, Guid id)
    {
        Id = id;
        UniqueCode = uniqueCode;
    }
}