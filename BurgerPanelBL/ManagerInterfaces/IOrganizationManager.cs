using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id);
    Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson();
    OrganizationClass GetFirstOrganization();
    void AddDocumentToPanel(Document document, PanelClass panel);
    IEnumerable<Document> GetAllDocuments();
    Task<IEnumerable<Document>> GetDocumentsForTenant(string tenantId);
    Document GetDocumentById(Guid documentId);
    void DeleteDocumentById(Guid documentId);
    Task<List<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId);
    OrganizationClass GetOrganizationFromUser(UserClass user);
}