using System.Collections;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionRepository : BaseRepository<Question>, IQuestionRepository
{
    /// <summary>
    /// Returns all usedQuestions of a QuestionGroup with their questions, options and questiongroups
    /// </summary>
    /// <param name="questionGroup"></param>
    /// <returns>An IEnumerable of UsedQuestions</returns>
    public async Task<IEnumerable<UsedQuestion>> ReadUsedQuestionsOfQuestionGroupAsync(Guid questionGroup)
    {
        return await Context.UsedQuestions.Where(q => q.QuestionGroup.QuestionGroupId == questionGroup)
            .Include(q => q.Question)
            .Include(o => o.Option)
            .Include(qG => qG.QuestionGroup)
            .ToList();
    }

    public QuestionGroup? ReadDefaultQuestions()
    {
        return _context.QuestionGroups
            .Include(q => q.Questions
                .OrderBy(q => q.QuestionText)
            )
            .ThenInclude(o => o.Options
                .OrderBy(op => op.Order)
            )
            .IgnoreQueryFilters()
            .FirstOrDefault(q => !(q.isLotingGroup) && !(q.isExtraQuestions) && q.Name == "DefaultQuestions");
    }

    public Recruitment ReadRecruitmentWithExtraQuestionGroup(Guid dtoRecruitmentId)
    {
        return _context.Recruitments.Include(q => q.ExtraQuestions)
            .SingleOrDefault(r => r.RecruitmentId == dtoRecruitmentId);
    }

    public IEnumerable<Option> ReadOptionsByQuestionId(Guid questionQuestionId)
    {
        return _context.Options.Where(o => o.QuestionId == questionQuestionId);
    }

    public Task CreateNewUsedQuestion(UsedQuestion newUsedQuestion)
    {
        _context.UsedQuestions.Add(newUsedQuestion);
        _context.SaveChanges();
        return Task.CompletedTask;
    }

    public IEnumerable<Code> ReadNextTenCodesFromQuestionGroupId(Guid questionGroupId, int currentPosition)
    {
        return _context.Codes
            .Where(q => q.GroupId == questionGroupId)
            .OrderBy(c => c.Value)
            .Skip(currentPosition)
            .Take(10);
    }

    public int ReadAmountOptionChosenInEnqueteFromOptionId(Guid optionId)
    {
        return _context.UsedQuestions.Count(o => o.Option.OptionId == optionId);
    }

    public string? ReadGeslachtFromQuestinGroup(QuestionGroup questionGroup)
    {
        return _context.UsedQuestions
            .Include(q => q.QuestionGroup)
            .Include(q => q.Question)
            .Include(o => o.Option)
            .FirstOrDefault(q => q.QuestionGroup == questionGroup && q.Question.QuestionText.ToLower().Equals("geslacht"))
            ?.Option.OptionText;
         

    }
}