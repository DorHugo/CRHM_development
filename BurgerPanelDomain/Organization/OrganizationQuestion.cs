using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDomain.Organization;

public class OrganizationQuestion
{
    [Key]
    public Guid Id { get; set; }
    public string QuestionText { get; set; }
    public List<OrganizationOption> Options {get; set;}
    
    public OrganizationQuestion(string questionText)
    {
        QuestionText = questionText;
        Options = new List<OrganizationOption>();
    }

    public OrganizationQuestion()
    {
    }

    public OrganizationQuestion(string questionText, List<OrganizationOption> options)
    {
        QuestionText = questionText;
        Options = options;
    }
}