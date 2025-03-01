using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BurgerPanelDomain.User;

public abstract class Roles : IdentityRole
{
    [Key]
    [Required(AllowEmptyStrings = false)]
    public override string Id { get; set; }
}