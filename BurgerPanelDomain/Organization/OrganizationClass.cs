using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class OrganizationClass : ITenanted
{
    public OrganizationClass(Guid organizationId, string name, List<OrganizationUser> organizationUsers,
        UserClass contactPersoon)
    {
        OrganizationId = organizationId;
        Name = name;
        OrganizationUsers = organizationUsers;
        ContactPersoon = contactPersoon;
        QuestionsAndAnswers = new List<OrganizationAnswerQuestion>();
    }

    public OrganizationClass()
    {
        QuestionsAndAnswers = new List<OrganizationAnswerQuestion>();
    }

    public OrganizationClass(string name)
    {
        Name = name;
        QuestionsAndAnswers = new List<OrganizationAnswerQuestion>();
    }

    [Key] [Required] public Guid OrganizationId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the name of your organization")]
    public string Name { get; set; }
    public List<OrganizationAnswerQuestion> QuestionsAndAnswers { get; set; }
    public List<OrganizationUser> OrganizationUsers { get; set; } = new();
    public IEnumerable<Facilitation>? Facilitations { get; set; }
    public string ContactPersoonId { get; set; }
    public virtual UserClass ContactPersoon { get; set; } = null!;

    public bool IsActive { get; set; }

    public string TenantId { get; set; }
}