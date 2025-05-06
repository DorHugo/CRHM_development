using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    Task<int> GetAmountOfPanels();
    PanelClass GetByName(string test);
    Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId);
    PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationIdWithCodes(Guid organizationId);
}