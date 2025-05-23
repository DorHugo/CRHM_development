using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IFacilitationManager : IManager<Facilitation>
{
     void DeleteFacilitationById(Guid facilitationId);
     Task<List<Facilitation>> GetFacilitationsWithPanels();
     IEnumerable<Facilitation> GetFacilitationsFromPanelId(Guid panelId);
}