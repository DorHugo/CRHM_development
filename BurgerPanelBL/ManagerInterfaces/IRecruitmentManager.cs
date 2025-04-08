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
    Recruitment GetExtraQuestionFromRecruitmentId(Guid result);
    Recruitment GetPanelFromRecruitmentId(Guid recruitmentGuid);
    IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId);
    void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers);
    Task<Recruitment> GetRecruitmentFromCode(string code);
    Task<int> GetCurrentSizeOfRecruitment(Guid recruitmentGuid);
}