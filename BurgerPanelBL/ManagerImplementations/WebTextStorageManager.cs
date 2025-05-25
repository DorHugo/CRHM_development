using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;

namespace BurgerPanelBL.ManagerImplementations;

public class WebTextStorageManager : BaseManager<WebTextStorage,IWebTextStorageRepository>, IWebTextStorageManager
{
    public WebTextStorageManager(IWebTextStorageRepository repository) : base(repository)
    {
    }

    public IEnumerable<WebTextStorage> GetHomePageText()
    {
        return Repository.ReadHomePageText();
    }

    public IEnumerable<WebTextStorage> GetPhasePageText()
    {
        return Repository.ReadPhasePageText();
    }
}
