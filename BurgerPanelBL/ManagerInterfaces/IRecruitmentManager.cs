using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IRecruitmentManager : IManager<Recruitment>
{
    public Task<bool> GenerateCodesAsync(int? amount, QuestionGroup questionGroup);
    public Task<Recruitment?> GetRecruitmentWithPanelFromUser(Guid userId);
    public void SendMailsTooSelectedParticipants(Recruitment recruitment, string subject, string body);
    Recruitment GetRecruitmentWithPanel(Guid id = default);
    Task<Recruitment?> GetExtraQuestionFromRecruitmentId(Guid result);
    Task<Recruitment?> GetPanelFromRecruitmentId(Guid recruitmentGuid);
    Task<IEnumerable<QuestionGroup>> GetQuestionGroupsByRecruitmentId(Guid recruitmentId);
    void AddAnswersTooExtraQuestion(UserClass user, Dictionary<string, string> answers);
    Task<Recruitment?> GetRecruitmentFromCode(string code);
    Task<int> GetCurrentSizeOfRecruitmentAsync(Guid recruitmentGuid);
    Task<Recruitment?> GetRecruitmentFromPanelIdWithCodes(Guid panelId);
    Task<Recruitment?> GetRecruitmentWithPanelAndParticipants(Guid recruitmentId);
    Task<Recruitment?> GetRecruitmentWithQuestionGroupsFromPanelId(Guid panelId);
}