using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Organization;

public class OrganizationAnswerQuestion
{
    public OrganizationAnswerQuestion(OrganizationQuestion question, OrganizationOption option,
        OrganizationClass organization)
    {
        Question = question;
        Option = option;
        Organization = organization;
    }

    public OrganizationAnswerQuestion()
    {
    }

    [Key] public OrganizationQuestion Question { get; set; }

    public OrganizationOption? Option { get; set; }

    [Key] public OrganizationClass Organization { get; set; }
}