using System.Security.Principal;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    OrganizationClass? ReadFirstOrganization();
    Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId);
    void CreateDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> ReadAllDocuments();
    Document ReadDocumentById(Guid documentId);
    void RemoveDocumentById(Guid documentId);
    OrganizationClass ReadOrganizationFromUser(UserClass user);
}