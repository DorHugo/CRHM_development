using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    Task<IEnumerable<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId);
    Task<OrganizationClass?> ReadOrganizationClassByIdWithAnswerQuestionsAsync(Guid id);
    Task<OrganizationQuestion> ReadOrganizationQuestionByGuidAsync(Guid id);
    Task<bool> CreateOrganizationAnswerQuestion(OrganizationAnswerQuestion organizationAnswerQuestion);
    Task<bool> ClearOrganizationAnswerQuestionsFromOrganization(Guid organizationId);
    Task<IEnumerable<OrganizationQuestion>> ReadOrganizationQuestionsWithOptionsAsync();
    Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id);
    Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson();
    Task<IEnumerable<Document>> ReadDocumentsForTenantAsync(string tenantId);
    Task<Document> CreateDocumentToPanelAsync(Document document);
    Task<int> ReadAmountOfDocumentsAsync();
    ValueTask<Document?> ReadDocumentByIdAsync(Guid documentId);
    Task<bool> RemoveDocumentById(Guid documentId);
    OrganizationClass? ReadOrganizationFromUser(UserClass user);
    Task<bool> UpdateDocumentAsync(Document document);
    Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId);
    Task<bool> UpdateOrganizationQuestionAsync(OrganizationQuestion organizationQuestion);
    Task<Document> CreateDocumentToPanel(Document document);
    Task<int> ReadAmountOfDocuments();
    Document ReadDocumentById(Guid documentId);
    void UpdateDocument(Document document);
    void UpdateOrganizationQuestion(OrganizationQuestion organizationQuestion);
    Task<IEnumerable<Document>> ReadDocumentsForPanel(Guid panelId);
    IEnumerable<Announcement> ReadAnnoucementsFromPanel(Guid panelId);
    Task CreateNewAnnouncement(Announcement newAnnouncement);
    OrganizationClass ReadOrganizationWithEverythingFromOrganizationId(Guid organizationId);
}