using BurgerPanelBL.GenericManager;
using BurgerPanelDomain;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IWebTextStorageManager : IManager<WebTextStorage>
{
    Task<IEnumerable<WebTextStorage>> GetHomePageText();
    Task<IEnumerable<WebTextStorage>> GetPhasePageText();
}