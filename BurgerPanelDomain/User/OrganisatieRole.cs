using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.User;

public class OrganisatieRole : Roles
{
    [Required(AllowEmptyStrings = false)]
    public string OrganizationName { get; set; }
    
    public string ContactPerson { get; set; }

    public OrganisatieRole(Guid id, string organizationName, string contactPerson)
    {
        Id = id;
        OrganizationName = organizationName;
        ContactPerson = contactPerson;
    }

    public OrganisatieRole(string organizationName, string contactPerson)
    {
        Id = Guid.NewGuid();
        OrganizationName = organizationName;
        ContactPerson = contactPerson;
    }   
}