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
    
    /// <summary>
    /// Returns a tenant that is found in the database
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A single tenant (nullable)</returns>
    public async Task<Tenant?> ReadByTenantIdAsync(string id)
    {
        return await Context.Tenants.SingleOrDefaultAsync(t => t.Id.Equals(id));
    }
    
    /// <summary>
    /// returns all tenants 
    /// </summary>
    /// <returns>IQueryable of tenant</returns>
    public IQueryable<Tenant> ReadAll()
    {
        return Context.Tenants.AsQueryable();
    }
}