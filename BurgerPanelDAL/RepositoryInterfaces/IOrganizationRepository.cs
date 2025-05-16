using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    Task<IEnumerable<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId);
    Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id);
    Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson();
    Task<IEnumerable<Document>> ReadDocumentsForTenantAsync(string tenantId);
    Task<Document> CreateDocumentToPanelAsync(Document document);
    Task<int> ReadAmountOfDocumentsAsync();
    ValueTask<Document?> ReadDocumentByIdAsync(Guid documentId);
    Task<bool> RemoveDocumentById(Guid documentId);
    OrganizationClass? ReadOrganizationFromUser(UserClass user);
    Task<bool> UpdateDocumentAsync(Document document);
}