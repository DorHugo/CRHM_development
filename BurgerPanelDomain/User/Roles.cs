using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.User;

public abstract class Roles
{
    [Key]
    public Guid Id { get; set; }
}