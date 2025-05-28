using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;

namespace BurgerPanelBL.ManagerImplementations;

public class WebTextStorageManager(IWebTextStorageRepository repository)
    : BaseManager<WebTextStorage, IWebTextStorageRepository>(repository), IWebTextStorageManager
{
    /// <summary>
    ///     Gets the text for the home page
    /// </summary>
    /// <returns>An IEnumerable of WebTextStorage</returns>
    public Task<IEnumerable<WebTextStorage>> GetHomePageText()
    {
        return Repository.ReadHomePageTextAsync();
    }

    /// <summary>
    ///     Gets the text for the phase page
    /// </summary>
    /// <returns>An IEnumerable of WebTextStorage</returns>
    public Task<IEnumerable<WebTextStorage>> GetPhasePageText()
    {
        return Repository.ReadPhasePageTextAsync();
    }
}