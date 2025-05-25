using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IUsedQuestionRepository : IRepository<UsedQuestion>
{
    Task<bool> CreateQuestionGroupToUsedQuestionAsync(UsedQuestion question);
}