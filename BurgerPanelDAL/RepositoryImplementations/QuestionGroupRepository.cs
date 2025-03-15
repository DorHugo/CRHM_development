using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionGroupRepository : BaseRepository<QuestionGroup>, IQuestionGroupRepository
{
    public QuestionGroupRepository(BurgerPanelDbContext context) : base(context)
    {
    }
    
}