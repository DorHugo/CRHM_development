using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    PanelClass GetByName(string test);
    PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId);
}