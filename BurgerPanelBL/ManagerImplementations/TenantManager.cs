using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelBL.ManagerImplementations;

public class TenantManager : BaseManager<Tenant, ITenantRepository>, ITenantManager
{
    public TenantManager(ITenantRepository repository) : base(repository)
    {
    }

    public Task<Tenant?> FindByTenantIdAsync(string id)
    {
        return Repository.FindByTenantIdAsync(id);
    }

 public Task<List<Tenant>> GetAllAsyncc()
{
    return Repository.ReadAllAsyncc().ToListAsync();
}
}