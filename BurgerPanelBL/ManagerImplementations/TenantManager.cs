using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;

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

    public List<Tenant> GetAll(){
        return Repository.GetAll();
    }
}