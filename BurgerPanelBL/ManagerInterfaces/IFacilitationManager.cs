using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IFacilitationManager : IManager<Facilitation>
{
    Task<bool> DeleteFacilitationByIdAsync(Guid facilitationId);
    Task<IEnumerable<Facilitation>> GetFacilitationsWithPanels();
}