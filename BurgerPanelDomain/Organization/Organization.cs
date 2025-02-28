using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class Organization
{
    public Organization(Guid organazationId, string name, List<OrganizationUser> organizationUsers,
        UserClass contactPersoon)
    {
        OrganazationId = organazationId;
        Name = name;
        OrganizationUsers = organizationUsers;
        ContactPersoon = contactPersoon;
    }

    public Organization()
    {
    }

    private Guid OrganazationId { get; set; }
    private string Name { get; set; }
    private List<OrganizationUser> OrganizationUsers { get; set; }
    private UserClass ContactPersoon { get; set; }

    private bool AddUser(UserClass user)
    {
        throw new NotImplementedException();
    }

    private bool CreatePanel(PanelClass panel)
    {
        throw new NotImplementedException();
    }
}