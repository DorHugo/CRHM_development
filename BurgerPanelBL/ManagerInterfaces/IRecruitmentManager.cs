using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IRecruitmentManager : IManager<Recruitment>
{
    public List<Code> GenerateCode(int amount, QuestionGroup group);
    public Recruitment? GetRecruitmentWithPanel(string userId);
    public QuestionGroup GetDefaultQuestionGroups();
    
}