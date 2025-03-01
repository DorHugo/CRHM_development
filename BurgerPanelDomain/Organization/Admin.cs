using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class Admin
{
    public Admin(UserClass user, OrganizationClass organizationClass)
    {
        User = user;
        OrganizationClass = organizationClass;
    }

    public Admin()
    {
    }

    private UserClass User { get; set; }
    private OrganizationClass OrganizationClass { get; set; }
}