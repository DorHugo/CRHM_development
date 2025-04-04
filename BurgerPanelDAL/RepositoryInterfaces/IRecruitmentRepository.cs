using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IRecruitmentRepository : IRepository<Recruitment>
{
    public Recruitment? ReadRecruitmentWithPanel(Guid userId);
    public QuestionGroup? ReadDefaultQuestionGroups();
    Recruitment? ReadRecruitment();
    Recruitment? ReadExtraQuestionFromRecruitmentId(Guid result);
    Task<Recruitment?> ReadRecruitmentFromCode(string code);
    Recruitment ReadPanelFromRecruitmentId(Guid recruitmentGuid);
}