using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BurgerPanelDomain.User;

public sealed class UserClass : IdentityUser
{
    public UserClass(string userName, string id, Roles role, bool isActive, string email) : base(userName)
    {
        Role = role;
        IsActive = isActive;
        Id = id;
        UserName = userName;
        Email = email;
    }

    public UserClass(Roles role, bool isActive)
    {
        Role = role;
        IsActive = isActive;
    }

    [Key] public override string Id { get; set; }

    [Required] public Roles Role { get; set; }

    public bool IsActive { get; set; }
}