using System.Security.Principal;
using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    OrganizationClass GetFirstOrganization();
    void AddDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> GetAllDocuments();
    Task<IEnumerable<Document>> GetDocumentsForTenant(string tenantId);
    Document GetDocumentById(Guid documentId);
    void DeleteDocumentById(Guid documentId);
    OrganizationClass GetOrganizationFromUser(UserClass user);
}