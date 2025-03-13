using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL;

public class QuestionRepository : BaseRepository<Question>, IQuestionRepository
{
    public QuestionRepository(BurgerPanelDbContext context) : base(context)
    {
    }
}