using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    Task<OrganizationClass?> ReadOrganizationClassByIdWithAnswerQuestionsAsync(Guid id);
    Task<OrganizationQuestion> ReadOrganizationQuestionByGuidAsync(Guid id);
    Task<bool> CreateOrganizationAnswerQuestion(OrganizationAnswerQuestion organizationAnswerQuestion);
    Task<bool> ClearOrganizationAnswerQuestionsFromOrganization(Guid organizationId);
    Task<IEnumerable<OrganizationQuestion>> ReadOrganizationQuestionsWithOptionsAsync();
    Task<List<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId);
    Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id);
    Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson();
    Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId);
    Task<Document> CreateDocumentToPanel(Document document);
    Task<int> ReadAmountOfDocuments();
    Document ReadDocumentById(Guid documentId);
    void RemoveDocumentById(Guid documentId);
    OrganizationClass ReadOrganizationFromUser(UserClass user);
    void UpdateDocument(Document document);
    void UpdateOrganizationQuestion(OrganizationQuestion organizationQuestion);
    Task<IEnumerable<Document>> ReadDocumentsForPanel(Guid panelId);
}