using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class Admin
{
    public Admin(UserClass user, Organization organization)
    {
        User = user;
        Organization = organization;
    }

    public Admin()
    {
    }

    private UserClass User { get; set; }
    private Organization Organization { get; set; }
}