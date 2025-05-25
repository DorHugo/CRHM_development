using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IQuestionGroupRepository : IRepository<QuestionGroup>
{
    Task<IEnumerable<QuestionGroup>> ReadQuestionGroupsByRecruitmentIdAsync(Guid recruitmentId);
    Task<QuestionGroup?> ReadQuestionGroupsByCodeAsync(string code);
    Task<QuestionGroup?> ReadExtraQuestionFromRecruitmentIdAsync(Guid recruitmentId);
    Task<IEnumerable<QuestionGroup>> ReadAllQuestionGroupsWithQuestionAndOptionsAsync();
}