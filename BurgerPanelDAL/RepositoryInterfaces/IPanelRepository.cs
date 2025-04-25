using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    PanelClass ReadByName(string test);
    void AddNewPanelParticipant(PanelParticipant panelParticipant);
    IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId);

    IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId);
    Document ReadProjectPaginaDocumentFromPanelId(Guid panelId);
}