using BurgerPanelBL.GenericManager;
using BurgerPanelDomain;

namespace BurgerPanelBL.ManagerInterfaces;

public interface ITenantManager : IManager<Tenant>
{
    public Task<Tenant?> FindByTenantIdAsync(string id);
    public List<Tenant> GetAll();
}