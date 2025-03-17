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
    
    public void AddToQuestionGroup(Question question, QuestionGroup questionGroup)
    {
        var group = _context.QuestionGroups.FirstOrDefault(qg => qg.QuestionGroupId == questionGroup.QuestionGroupId);
        var newQuestion = new Question() { QuestionId = question.QuestionId, QuestionText = question.QuestionText };
        group?.Questions.Add(newQuestion);
    }

    public void AddOptionToQuestion(Option option, Question question, QuestionGroup questionGroup)
    {
        var group = _context.QuestionGroups
            .Include(qg => qg.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefault(qg => qg.QuestionGroupId == questionGroup.QuestionGroupId);
        var existingQuestion = group.Questions.FirstOrDefault(q => q.QuestionId == question.QuestionId);
        var newOption = new Option
        {
            OptionId = Guid.NewGuid(),
            OptionText = option.OptionText,
            idQuestion = existingQuestion.QuestionId
        };
        _context.Options.Add(newOption);
        _context.SaveChanges();
    }

    public Question ReadQuestionWithId(string? questionQuestionId)
    {
        return _context.Questions.
            Include(o => o.Options)
            .SingleOrDefault(Q => Q.QuestionId.ToString() == questionQuestionId);
        
    }
}