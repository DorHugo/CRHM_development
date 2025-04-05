using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryImplementations;

public class FacilitationRepository : BaseRepository<Facilitation>, IFaciliationRepository
{
    public FacilitationRepository(BurgerPanelDbContext context) : base(context)
    {
    }
    
    public void RemoveFacilitationById(Guid facilitationId)
    {
        _context.Facilitations
            .Remove(_context.Facilitations.Find(facilitationId)!);
        _context.SaveChanges();
    }
    
}