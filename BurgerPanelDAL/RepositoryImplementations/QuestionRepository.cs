using System.Collections;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionRepository : BaseRepository<Question>, IQuestionRepository
{
    public QuestionRepository(BurgerPanelDbContext context) : base(context)
    {
    }


    public IEnumerable<UsedQuestion> ReadUsedQuestionsOfQuestionGroup(Guid questionGroup)
    {
        return _context.UsedQuestions.Where(q => q.QuestionGroup.QuestionGroupId == questionGroup)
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
        _context.ChangeTracker.Clear();
        return Task.CompletedTask;
    }

    public IEnumerable<Code> ReadNextTenCodesFromQuestionGroupId(Guid questionGroupId,int currentPosition)
    {
        return _context.Codes
            .Where(q => q.GroupId == questionGroupId)
            .OrderBy(c => c.Value)
            .Skip(currentPosition)
            .Take(10);
    }

    public QuestionGroup? ReadEnqueteFromPanelId(Guid panelId)
    {
        return _context.Panels.Where(p => panelId == p.PanelId).Include(panelClass => panelClass.Enquete).SingleOrDefault()?.Enquete;
    }

    public OptionSelection CreateOptionSelection(OptionSelection optionSelection)
    {
        _context.OptionSelections.Add(optionSelection);
        _context.SaveChanges();
        return optionSelection;
    }
}