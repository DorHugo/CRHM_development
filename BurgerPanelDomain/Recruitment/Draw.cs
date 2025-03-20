using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Recruitment;

public class Draw
{
    public Draw(Guid drawId, bool isDefault, int amount, List<UserClass> users)
    {
        DrawId = drawId;
        IsDefault = isDefault;
        Amount = amount;
        Users = users;
    }

    public Draw(bool isDefault, int amount, List<UserClass> users)
    {
        DrawId = Guid.NewGuid();
        IsDefault = isDefault;
        Amount = amount;
        Users = users;
    }

    public Draw(bool isDefault, int amount)
    {
        DrawId = Guid.NewGuid();
        Users = new List<UserClass>();
        IsDefault = isDefault;
        Amount = amount;
    }

    [Key] [Required] public Guid DrawId { get; set; }

    public bool IsDefault { get; set; }

    public int Amount { get; set; }

    public List<UserClass> Users { get; set; }
}