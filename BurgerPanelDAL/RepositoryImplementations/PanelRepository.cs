using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelRepository : BaseRepository<PanelClass>, IPanelRepository
{
    public PanelRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public async Task<int> GetAmountOfPanelsAsync()
    {
        return await _dbSet.CountAsync();
    }

    public async Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId)
    {
        return await _context.Panels.Where(p => p.TenantId == tenantId).ToListAsync();
    }

    public PanelClass ReadByName(string test)
    {
        return _context.Panels.Where(p => p.Topic == test).SingleOrDefault();
    }

    public void AddNewPanelParticipant(PanelParticipant panelParticipant)
    {
        _context.PanelParticipants.Add(panelParticipant);
        _context.SaveChanges();
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId)
    {
        return _context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToList();
    }
}