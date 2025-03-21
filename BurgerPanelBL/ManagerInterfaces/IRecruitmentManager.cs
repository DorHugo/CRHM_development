using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IRecruitmentManager : IManager<Recruitment>
{
    public List<Code> GenerateCodes(int? amount, QuestionGroup questionGroup);
    public Recruitment? GetRecruitmentWithPanel(Guid userId);
    public QuestionGroup GetDefaultQuestionGroups();
    public void SendMailsTooSelectedParticipants(Recruitment recruitment);
    Recruitment GetRecruitment();
    IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId);
    void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers);
    Recruitment GetRecruitmentFromCode(string code);
}