using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IWebTextStorageRepository : IRepository<WebTextStorage>
{
    Task<IEnumerable<WebTextStorage>> ReadHomePageTextAsync();
    Task<IEnumerable<WebTextStorage>> ReadPhasePageTextAsync();
}