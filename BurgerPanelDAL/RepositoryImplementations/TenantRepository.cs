using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class TenantRepository : BaseRepository<Tenant>, ITenantRepository
{
    public TenantRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public Task<Tenant?> FindByTenantIdAsync(string id)
    {
          return _context.Tenants.SingleOrDefaultAsync(t => t.Id == id);
    }

    public IQueryable<Tenant> ReadAllAsyncc()
{
    return _context.Tenants.AsQueryable();
}
}