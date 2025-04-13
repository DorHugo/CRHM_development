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
        return _context.UsedQuestions.Where(q => q.QuestionGroupId == questionGroup).ToList();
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
            .FirstOrDefault(q => !(q.isLotingGroup) && !(q.isExtraQuestions));
    }
}