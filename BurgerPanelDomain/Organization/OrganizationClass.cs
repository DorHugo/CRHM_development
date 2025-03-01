using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class OrganizationClass
{
    public OrganizationClass(Guid id, string name, List<OrganizationUser> organizationUsers,
        UserClass contactPersoon)
    {
        Id = id;
        Name = name;
        OrganizationUsers = organizationUsers;
        ContactPersoon = contactPersoon;
    }

    public OrganizationClass()
    {
    }

    [Key] [Required] public Guid Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the name of your organization")]
    public string Name { get; set; }

    public List<OrganizationUser> OrganizationUsers { get; set; }
    public UserClass ContactPersoon { get; set; }

    private bool AddUser(UserClass user)
    {
        throw new NotImplementedException();
    }

    private bool CreatePanel(PanelClass panel)
    {
        throw new NotImplementedException();
    }
}