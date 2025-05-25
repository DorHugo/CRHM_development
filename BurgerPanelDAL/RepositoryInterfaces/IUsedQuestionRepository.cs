using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IUsedQuestionRepository : IRepository<UsedQuestion>
{
    Task<bool> CreateUsedQuestionAsync(UsedQuestion question);
}