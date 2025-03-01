using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Organization;

namespace BurgerPanelDomain.User;

public sealed class OrganisatieRole : Roles
{
    public OrganisatieRole()
    {
    }

    public OrganisatieRole(string id, OrganizationUser organization, string contactPerson)
    {
        Id = id;
        Organization = organization;
        ContactPerson = contactPerson;
    }

    public OrganisatieRole(OrganizationUser organization, string contactPerson)
    {
        Id = Guid.NewGuid().ToString();
        Organization = organization;
        ContactPerson = contactPerson;
    }

    [Required] public OrganizationUser Organization { get; set; }

    public string ContactPerson { get; set; }
}