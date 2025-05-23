using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class UsedQuestionRepository(BurgerPanelDbContext context)
    : BaseRepository<UsedQuestion>(context), IUsedQuestionRepository
{
    /// <summary>
    /// Adds a questionGroup to an usedQuestion
    /// </summary>
    /// <param name="question"></param>
    /// <param name="questionGroup"></param>
    /// <returns></returns>
    public async Task<bool> CreateQuestionGroupToUsedQuestionAsync(UsedQuestion question)
    {
        Context.UsedQuestions.Add(question);
        return await Context.SaveChangesAsync() > 0;
    }
}