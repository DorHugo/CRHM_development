using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class OrganizationUser
{
    public OrganizationUser(List<Organization> organazations, List<UserClass> users)
    {
        Organazations = organazations;
        Users = users;
    }

    public OrganizationUser()
    {
    }

    private List<Organization> Organazations { get; set; }
    private List<UserClass> Users { get; set; }
}