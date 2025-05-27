using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelBL.ManagerImplementations;

public class TenantManager(ITenantRepository repository)
    : BaseManager<Tenant, ITenantRepository>(repository), ITenantManager
{
    /// <summary>
    ///     Gets the tenant by its id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A Tenant (nullable)</returns>
    public Task<Tenant?> FindByTenantIdAsync(string id)
    {
        return Repository.ReadByTenantIdAsync(id);
    }

    /// <summary>
    ///     Gets all tenants
    /// </summary>
    /// <returns>A list of tenant</returns>
    public Task<List<Tenant>> GetAll()
    {
        return Repository.ReadAll().ToListAsync();
    }
}