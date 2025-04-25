using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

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
    

    public IEnumerable<Document> GetDocumentsFromPanel(Guid PanelId)
    {
        return Repository.ReadDocumentsFromPanel(PanelId);
    }

    public Document GetProjectPaginaDocumentFromPanelId(Guid PanelId)
    {
        return Repository.ReadProjectPaginaDocumentFromPanelId(PanelId);
    }
}

