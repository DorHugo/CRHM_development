using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class Admin
{
    public Admin(UserClass user, OrganizationClass organizationClass)
    {
        User = user;
        Organization = organizationClass;
    }

    public Admin()
    {
    }

    public UserClass User { get; set; }
    public OrganizationClass Organization { get; set; }
}