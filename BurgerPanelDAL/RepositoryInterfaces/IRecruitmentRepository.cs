using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IRecruitmentRepository : IRepository<Recruitment>
{
    public Task<Recruitment?> ReadRecruitmentWithPanelByUserAsync(Guid userId);
    Recruitment ReadRecruitmentWithPanel(Guid id = default);
    Task<Recruitment?> ReadExtraQuestionFromRecruitmentIdAsync(Guid recruitmentId);
    Task<Recruitment?> ReadPanelFromRecruitmentId(Guid recruitmentGuid);
    Task<Recruitment?> ReadRecruitmentFromCodeAsync(string code);
    Task<IEnumerable<QuestionGroup>> ReadQuestionGroupsByRecruitmentIdAsync(Guid recruitmentId);
    Task<Recruitment?> ReadRecruitmentFromPanelIdWithCodes(Guid panelId);
    Task<Recruitment?> ReadRecruitmentWithPanelAndParticipants(Guid recruitmentId);
    Task<Recruitment?> ReadRecruitmentWithQuestionGroupsFromPanelId(Guid panelId);
}