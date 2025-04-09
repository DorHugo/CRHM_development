using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionRepository : BaseRepository<Question>, IQuestionRepository
{
    public QuestionRepository(BurgerPanelDbContext context) : base(context)
    {
    }
    
    
}