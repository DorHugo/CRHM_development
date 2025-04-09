using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class UsedQuestionRepository : BaseRepository<UsedQuestion>, IUsedQuestionRepository
{
    public UsedQuestionRepository(BurgerPanelDbContext context) : base(context)
    {
    }
    
    public void AddQuestionGroupToUsedQuestion(UsedQuestion question, QuestionGroup questionGroup)
    {
        question.QuestionGroup = questionGroup;
        _context.UsedQuestions.Add(question);
        _context.SaveChanges();
    }

    
}