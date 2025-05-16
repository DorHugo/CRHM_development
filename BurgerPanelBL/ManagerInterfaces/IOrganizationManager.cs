using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id);
    Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson();

    Document AddDocumentToPanel(string title, byte[] data, string? fileType, Guid panelId, DateTime createdAt,
        Visibility visibility);

    Task<int> GetAmountOfDocuments();
    Task<IEnumerable<Document>> GetDocumentsForTenant(string tenantId);
    ValueTask<Document?> GetDocumentById(Guid documentId);
    void DeleteDocumentById(Guid documentId);
    Task<IEnumerable<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId);
    OrganizationClass? GetOrganizationFromUser(UserClass user);
    Task ChangeDocumentAsync(Document document);
}