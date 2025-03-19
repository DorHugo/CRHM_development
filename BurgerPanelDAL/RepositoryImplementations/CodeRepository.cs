using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class CodeRepository : BaseRepository<Code>, ICodeRepository
{
    public CodeRepository(BurgerPanelDbContext context) : base(context)
    {
    }
}