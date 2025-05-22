using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    Task<OrganizationClass?> GetOrganizationClassByIdWithAnswerQuestionsAsync(Guid id);
    Task<OrganizationQuestion> GetOrganizationQuestionByGuidAsync(Guid id);
    Task<bool> AddOrganizationAnswerQuestionAsync(Guid organizationId, Guid questionId, Guid optionId);
    Task<bool> ClearOrganizationAnswerQuestionsFromOrganization(Guid organizationId);
    Task<IEnumerable<OrganizationQuestion>> GetOrganizationQuestionsWithOptions();
    Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id);
    Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson();

    Document AddDocumentToPanel(string title, byte[] data, string? fileType, Guid panelId, DateTime createdAt,
        Visibility visibility);

    Task<IEnumerable<Document>> GetDocumentsForTenant(string tenantId);
    ValueTask<Document?> GetDocumentById(Guid documentId);
    Task<int> GetAmountOfDocuments();
    Document GetDocumentById(Guid documentId);
    void DeleteDocumentById(Guid documentId);
    Task<IEnumerable<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId);
    OrganizationClass? GetOrganizationFromUser(UserClass user);
    Task ChangeDocumentAsync(Document document);
    Task<List<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId);
    OrganizationClass GetOrganizationFromUser(UserClass user);
    void ChangeDocument(Document document);
    void ChangeOrganizationQuestion(OrganizationQuestion organizationQuestion);
}