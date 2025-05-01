using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    Task<List<OrganizationClass>> GetOrganizationFromTenantAndUser(string tenantId, Guid userId);
    Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPerson(Guid id);
    Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson();
    OrganizationClass? ReadFirstOrganization();
    Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId);
    void CreateDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> ReadAllDocuments();
    Document ReadDocumentById(Guid documentId);
    void RemoveDocumentById(Guid documentId);
    OrganizationClass ReadOrganizationFromUser(UserClass user);
}