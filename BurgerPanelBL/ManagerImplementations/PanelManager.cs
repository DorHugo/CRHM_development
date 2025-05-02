using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerImplementations;

public class PanelManager : BaseManager<PanelClass, IPanelRepository>, IPanelManager
{
    public PanelManager(IPanelRepository repository) : base(repository)
    {
    }

    public PanelClass GetByName(string test)
    {
        return Repository.ReadByName(test);
    }

    public PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel)
    {
        Repository.AddNewPanelParticipant(panelParticipant);
         panelPanel.Participants.Add(panelParticipant);
         Repository.UpdateAsync(panelPanel);
         return panelPanel;
    }

    public IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationId(organizationId);
    }

    public PanelClass GetPanelFromPanelLidByUser(UserClass? user)
    {
        return Repository.ReadPanelFromPanelLidByUser(user);
    }
}

