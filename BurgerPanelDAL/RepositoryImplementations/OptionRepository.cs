using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OptionRepository : BaseRepository<Option>, IOptionRepository
{
    public OptionRepository(BurgerPanelDbContext context) : base(context)
    {
    }
}