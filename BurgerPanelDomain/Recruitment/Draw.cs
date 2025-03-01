using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Recruitment;

public class Draw
{
    public Draw(Guid id, bool isDefault, int amount, List<UserClass> users)
    {
        Id = id;
        IsDefault = isDefault;
        Amount = amount;
        Users = users;
    }

    public Draw(bool isDefault, int amount, List<UserClass> users)
    {
        Id = Guid.NewGuid();
        IsDefault = isDefault;
        Amount = amount;
        Users = users;
    }

    public Draw(bool isDefault, int amount)
    {
        Id = Guid.NewGuid();
        Users = new List<UserClass>();
        IsDefault = isDefault;
        Amount = amount;
    }

    [Key] [Required] public Guid Id { get; set; }

    public bool IsDefault { get; set; }

    public int Amount { get; set; }

    public List<UserClass> Users { get; set; }
}