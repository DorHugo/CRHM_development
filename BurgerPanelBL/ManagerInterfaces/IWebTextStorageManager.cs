using BurgerPanelBL.GenericManager;
using BurgerPanelDomain;


namespace BurgerPanelBL.ManagerInterfaces;

public interface IWebTextStorageManager : IManager<WebTextStorage>
{
    IEnumerable<WebTextStorage> GetHomePageText();
    IEnumerable<WebTextStorage> GetPhasePageText();
}