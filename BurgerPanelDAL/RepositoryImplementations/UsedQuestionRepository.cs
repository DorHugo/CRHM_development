using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class UsedQuestionRepository(BurgerPanelDbContext context)
    : BaseRepository<UsedQuestion>(context), IUsedQuestionRepository
{
    /// <summary>
    ///     Creates a UsedQuestion
    /// </summary>
    /// <param name="question"></param>
    /// <returns>Whether a UsedQuestion is created</returns>
    public async Task<bool> CreateUsedQuestionAsync(UsedQuestion question)
    {
        Context.UsedQuestions.Add(question);
        return await Context.SaveChangesAsync() > 0;
    }
}