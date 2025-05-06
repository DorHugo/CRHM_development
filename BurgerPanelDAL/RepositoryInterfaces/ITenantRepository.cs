using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface ITenantRepository : IRepository<Tenant>
{
    public Task<Tenant?> FindByTenantIdAsync(string id);
    public Task<List<Tenant>> GetAllAsync();


}