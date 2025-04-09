using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    OrganizationClass? ReadFirstOrganization();
    void CreateDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> ReadAllDocuments();
    Document ReadDocumentById(Guid documentId);
    void RemoveDocumentById(Guid documentId);
}