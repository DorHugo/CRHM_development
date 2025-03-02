using Microsoft.AspNetCore.Identity;

namespace BurgerPanelDomain.User;

public abstract class Roles : IdentityRole
{
    protected Roles()
    {
    }

    protected Roles(string roleName) : base(roleName)
    {
    }
}