using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore;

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

    public async Task<List<Facilitation>> ReadFacilitationsWithPanels()
    {
        return await _dbSet.Include(f => f.Panel).ToListAsync();
    }

    public IEnumerable<Facilitation> ReadFacilitationsFromPanelId(Guid panelId)
    {
        return _context.Facilitations.Where(f => f.PanelId == panelId);
    }
}