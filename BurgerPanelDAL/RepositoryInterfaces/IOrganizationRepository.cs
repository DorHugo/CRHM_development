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
    Task<bool> ClearOrganizationAnswerQuestionsFromOrganizationAsync(Guid organizationId);
    Task<IEnumerable<OrganizationQuestion>> ReadOrganizationQuestionsWithOptionsAsync();
    Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id);
    Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPersonAsync();
    Task<Document> CreateDocumentToPanelAsync(Document document);
    Task<int> ReadAmountOfDocumentsAsync();
    ValueTask<Document?> ReadDocumentByIdAsync(Guid documentId);
    Task<bool> RemoveDocumentById(Guid documentId);
    Task<OrganizationClass?> ReadOrganizationFromUserAsync(UserClass user);
    Task<bool> UpdateDocumentAsync(Document document);
    Task<bool> UpdateOrganizationQuestionAsync(OrganizationQuestion organizationQuestion);
    Task<IEnumerable<Document>> ReadDocumentsForPanelAsync(Guid panelId);
    Task<IEnumerable<Announcement>> ReadAnnoucementsFromPanelAsync(Guid panelId);
    Task CreateNewAnnouncementAsync(Announcement newAnnouncement);
    Task<OrganizationClass?> ReadOrganizationWithEverythingFromOrganizationIdAsync(Guid organizationId);
    OrganizationClass ReadOrganizationFromPanel(Guid panelId);
}