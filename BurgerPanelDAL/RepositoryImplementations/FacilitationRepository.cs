using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class FacilitationRepository(BurgerPanelDbContext context)
    : BaseRepository<Facilitation>(context), IFaciliationRepository
{
    /// <summary>
    ///     Reads all the facilitations together with their panel
    /// </summary>
    /// <returns>List of facilitations</returns>
    public async Task<IEnumerable<Facilitation>> ReadAllFacilitationsWithPanels()
    {
        return await DbSet.Include(f => f.Panel).ToListAsync();
    }

    public IEnumerable<Facilitation> ReadFacilitationsFromPanelId(Guid panelId)
    {
        return _context.Facilitations.Where(f => f.PanelId == panelId);
    }
}