using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Organization;

public class OrganizationUser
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
    
    public List<QuestionGroup> QuestionGroups { get; set; } = new List<QuestionGroup>();

    public void AddQuestionGroup(QuestionGroup questionGroup)
    {
        QuestionGroups.Add(questionGroup);
    }
}