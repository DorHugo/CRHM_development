using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    PanelClass ReadByName(string test);
    void AddNewPanelParticipant(PanelParticipant panelParticipant);
    IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId);
    PanelClass ReadPanelFromPanelLidByUser(UserClass? user);
    Enquete? ReadEnqueteFromPanelId(Guid panelId);
    Enquete? ReadEnqueteById(Guid enqueteId);
    void CreateEnquete(Enquete enquete);
    void UpdateEnquete(Enquete enquete);
    PanelClass ReadPanelFromEnquete(Guid enqueteEnqueteId);

    IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId);
    Document ReadProjectPaginaDocumentFromPanelId(Guid panelId);
}