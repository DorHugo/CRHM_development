using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IRecruitmentManager : IManager<Recruitment>
{
    public Task<bool> GenerateCodes(int? amount, QuestionGroup questionGroup);
    public Recruitment? GetRecruitmentWithPanelFromUser(Guid userId);
    public void SendMailsTooSelectedParticipants(Recruitment recruitment, string subject, string body);
    Recruitment GetRecruitmentWithPanel(Guid id = default);
    Recruitment GetExtraQuestionFromRecruitmentId(Guid result);
    Recruitment GetPanelFromRecruitmentId(Guid recruitmentGuid);
    IEnumerable<QuestionGroup> GetQuestionGroupsByRecruitmentId(Guid recruitmentId);
    void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers);
    Task<Recruitment?> GetRecruitmentFromCode(string code);
    Task<int> GetCurrentSizeOfRecruitment(Guid recruitmentGuid);
    Recruitment? GetRecruitmentFromPanelIdWithCodes(Guid panelId);
    Recruitment GetRecruitmentWithPanelAndParticipants(Guid recruitmentId);
    Recruitment GetRecruitmentWithQuestionGroups(Guid recruitmentId);
}

