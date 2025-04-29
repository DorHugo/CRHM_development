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
    void CreateDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> ReadAllDocumentsFromPanel();
    Document ReadDocumentById(Guid documentId);
    void RemoveDocumentById(Guid documentId);
    OrganizationClass ReadOrganizationFromUser(UserClass user);
    void UpdateDocument(Document document);
}