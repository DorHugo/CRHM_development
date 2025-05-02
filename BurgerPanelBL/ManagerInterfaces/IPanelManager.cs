using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    PanelClass GetByName(string test);
    PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId);
    PanelClass GetPanelFromPanelLidByUser(UserClass? user);
}