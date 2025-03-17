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
        question.idQuestionGroup = questionGroup.QuestionGroupId;
        _context.SaveChanges();
    }

    public void AddOptionToQuestion(Option option, Question question)
    {
        option.idQuestion = question.QuestionId;
        _context.SaveChanges();

    }

    public Question ReadQuestionWithId(string? questionQuestionId)
    {
        return _context.Questions.
            Include(o => o.Options)
            .SingleOrDefault(Q => Q.QuestionId.ToString() == questionQuestionId);
        
    }
}