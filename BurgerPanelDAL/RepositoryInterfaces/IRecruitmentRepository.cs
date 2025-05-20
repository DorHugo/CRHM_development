using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IRecruitmentRepository : IRepository<Recruitment>
{
    public Recruitment? ReadRecruitmentWithPanelByUser(Guid userId);
    Recruitment ReadRecruitmentWithPanel(Guid id = default);
    Recruitment? ReadExtraQuestionFromRecruitmentId(Guid result);
    Recruitment ReadPanelFromRecruitmentId(Guid recruitmentGuid);
    Task<Recruitment?> ReadRecruitmentFromCode(string code);
    IEnumerable<QuestionGroup> ReadQuestionGroupsByRecruitmentId(Guid recruitmentId);
    Recruitment? ReadRecruitmentFromPanelIdWithCodes(Guid panelId);
    Recruitment ReadRecruitmentWithPanelAndParticipants(Guid recruitmentId);
    Recruitment ReadRecruitmentWithQuestionGroups(Guid recruitmentId);
}