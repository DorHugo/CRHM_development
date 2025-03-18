using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IRecruitmentManager : IManager<Recruitment>
{
    public List<Code> GenerateCodes(int amount, QuestionGroup questionGroup);
    public Recruitment? GetRecruitmentWithPanel(string userId);
    public QuestionGroup GetDefaultQuestionGroups();
    public void SendMailsTooSelectedParticipants(Recruitment recruitment);
}