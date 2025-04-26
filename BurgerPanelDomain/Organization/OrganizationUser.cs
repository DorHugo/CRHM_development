using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class OrganizationUser : ITenanted
{
    public OrganizationUser(OrganizationClass organization, UserClass user)
    {
        Organization = organization;
        User = user;
    }

    public OrganizationUser()
    {
    }

    public OrganizationClass Organization { get; set; }
    public UserClass User { get; set; }

    public string TenantId { get; set; }
}