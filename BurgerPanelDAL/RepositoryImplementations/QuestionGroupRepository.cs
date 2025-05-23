using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionGroupRepository(BurgerPanelDbContext context)
    : BaseRepository<QuestionGroup>(context), IQuestionGroupRepository
{
    /// <summary>
    /// Returns all the questiongroups that are loting groups from a recruitment
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>An IEnumerable of Questiongroup</returns>
    public async Task<IEnumerable<QuestionGroup>> ReadQuestionGroupsByRecruitmentIdAsync(Guid recruitmentId)
    {
        return await Context.QuestionGroups.Where(qg => qg.RecruitmentId == recruitmentId).Include(c => c.Codes)
            .Where(q => q.isLotingGroup)
            .ToListAsync();
    }
    
    /// <summary>
    /// Returns a questiongroup that contains the given code
    /// </summary>
    /// <param name="code"></param>
    /// <returns>A single questiongroup (nullable)</returns>
    public async Task<QuestionGroup?> ReadQuestionGroupsByCodeAsync(string code)
    {
        return await Context.QuestionGroups.SingleOrDefaultAsync(qg => qg.Codes.Any(c => c.Value == code));
    }

    /// <summary>
    /// Returns all the extra questions in a recruimtent
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>A single questionGroup with extra questions</returns>
    public async Task<QuestionGroup?> ReadExtraQuestionFromRecruitmentIdAsync(Guid recruitmentId)
    {
        var test = await Context.QuestionGroups.Include(qg => qg.Recruitment).Include(q => q.Questions)
            .ThenInclude(o => o.Options).SingleOrDefaultAsync(q => q.RecruitmentId == recruitmentId && q.isExtraQuestions);
        return test;
    }
    
    /// <summary>
    /// Reads all questiongroups with questions and options
    /// </summary>
    /// <returns>An IEnumerable of all questionGroups with options and questions</returns>
    public async Task<IEnumerable<QuestionGroup>> ReadAllQuestionGroupsWithQuestionAndOptionsAsync()
    {
        return await Context.QuestionGroups.Include(q => q.Questions).ThenInclude(o => o.Options).ToListAsync();
    }
}