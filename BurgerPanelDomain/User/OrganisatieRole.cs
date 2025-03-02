using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Organization;

namespace BurgerPanelDomain.User;

public sealed class OrganisatieRole : Roles
{
    public OrganisatieRole() : base("Organisatie")
    {
    }

    public OrganisatieRole(OrganizationUser organization, string contactPerson) : base("Organisatie")
    {
        Organization = organization;
        ContactPerson = contactPerson;
    }

    [Required] public OrganizationUser Organization { get; set; }

    public string ContactPerson { get; set; }
}