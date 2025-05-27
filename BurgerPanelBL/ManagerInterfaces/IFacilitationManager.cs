using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IFacilitationManager : IManager<Facilitation>
{
    Task<IEnumerable<Facilitation>> GetFacilitationsFromPanelId(Guid panelId);
    Task<bool> DeleteFacilitationByIdAsync(Guid facilitationId);
    Task<IEnumerable<Facilitation>> GetFacilitationsWithPanels();
}