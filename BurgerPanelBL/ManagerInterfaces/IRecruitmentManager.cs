using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IRecruitmentManager : IManager<Recruitment>
{
    public List<Code> GenerateCodes(int amount, QuestionGroup questionGroup);
    
}