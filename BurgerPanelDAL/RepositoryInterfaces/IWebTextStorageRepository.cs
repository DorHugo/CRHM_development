using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IWebTextStorageRepository : IRepository<WebTextStorage>
{
    IEnumerable<WebTextStorage> ReadHomePageText();
    IEnumerable<WebTextStorage> ReadPhasePageText();
}