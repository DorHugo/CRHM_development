using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionRepository(BurgerPanelDbContext context) : BaseRepository<Question>(context), IQuestionRepository
{
    /// <summary>
    ///     Returns all usedQuestions of a QuestionGroup with their questions, options and questiongroups
    /// </summary>
    /// <param name="questionGroup"></param>
    /// <returns>An IEnumerable of UsedQuestions</returns>
    public async Task<IEnumerable<UsedQuestion>> ReadUsedQuestionsOfQuestionGroupAsync(Guid questionGroup)
    {
        return await Context.UsedQuestions.Include(q => q.QuestionGroup)
            .Where(q => q.QuestionGroup!.QuestionGroupId == questionGroup)
            .Include(q => q.Question)
            .Include(o => o.Option)
            .Include(qG => qG.QuestionGroup)
            .ToListAsync();
    }

    /// <summary>
    ///     Reads all default questions with their questions (order by questionText) and options (ordered by Order in option).
    ///     Not filtered on tenant.
    /// </summary>
    /// <returns>A questiongroup (nullable)</returns>
    public async Task<QuestionGroup?> ReadDefaultQuestionsAsync()
    {
        return await Context.QuestionGroups
            .Include(qg => qg.Questions
                .OrderBy(q => q.QuestionText)
            )
            .ThenInclude(o => o.Options
                .OrderBy(op => op.Order)
            )
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(q => !q.isLotingGroup && !q.isExtraQuestions && q.Name == "DefaultQuestions");
    }

    /// <summary>
    ///     returns a recruitment together with its extra questions
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>A single recruitment (nullable)</returns>
    public async Task<Recruitment?> ReadRecruitmentWithExtraQuestionGroupAsync(Guid recruitmentId)
    {
        return await Context.Recruitments.Include(q => q.ExtraQuestions)
            .SingleOrDefaultAsync(r => r.RecruitmentId == recruitmentId);
    }

    /// <summary>
    ///     returns all options with a question
    /// </summary>
    /// <param name="questionQuestionId"></param>
    /// <returns>An IEnumerable of option</returns>
    public async Task<IEnumerable<Option>> ReadOptionsByQuestionIdAsync(Guid questionQuestionId)
    {
        return await Context.Options.Where(o => o.QuestionId == questionQuestionId).ToListAsync();
    }

    /// <summary>
    ///     returns whether a usedQuestion is created
    /// </summary>
    /// <param name="newUsedQuestion"></param>
    /// <returns>Returns whether the add has succeeded or not</returns>
    public async Task<bool> CreateUsedQuestionAsync(UsedQuestion newUsedQuestion)
    {
        Context.UsedQuestions.Add(newUsedQuestion);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Returns the next 10 codes of a questionGroup by the currentposition
    /// </summary>
    /// <param name="questionGroupId"></param>
    /// <param name="currentPosition"></param>
    /// <returns>An IEnumerable of Code</returns>
    public IEnumerable<Code> ReadNextTenCodesFromQuestionGroupId(Guid questionGroupId, int currentPosition)
    {
        return Context.Codes
            .Where(q => q.GroupId == questionGroupId)
            .OrderBy(c => c.Value)
            .Skip(currentPosition)
            .Take(10);
    }

    /// <summary>
    ///     Returns the amount of chosen options in an enquete
    /// </summary>
    /// <param name="optionId"></param>
    /// <returns>The amount of options chosen in an enquete</returns>
    public async Task<int> ReadAmountOptionChosenInEnqueteFromOptionIdAsync(Guid optionId)
    {
        return await Context.UsedQuestions.CountAsync(o => o.Option.OptionId == optionId);
    }

    /// <summary>
    ///     Returns the geslacht of a questionGroup
    /// </summary>
    /// <param name="questionGroup"></param>
    /// <returns>A string with the geslacht of a Questiongroup</returns>
    public string? ReadGeslachtFromQuestionGroup(QuestionGroup questionGroup)
    {
        return Context.UsedQuestions
            .Include(q => q.QuestionGroup)
            .Include(q => q.Question)
            .Include(o => o.Option)
            .FirstOrDefault(q =>
                q.QuestionGroup == questionGroup && q.Question.QuestionText.ToLower().Equals("geslacht"))
            ?.Option.OptionText;
    }
}