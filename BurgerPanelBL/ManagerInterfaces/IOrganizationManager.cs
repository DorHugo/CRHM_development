using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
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
    void DeleteDocumentById(Guid documentId);
    void ChangeDocument(Document document);
    Task<IEnumerable<Document>> GetDocumentsForPanel(Guid panelId);
    Task ChangeDocumentAsync(Document document);
    Task<IEnumerable<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId);
    OrganizationClass? GetOrganizationFromUser(UserClass user);
    Task ChangeOrganizationQuestion(OrganizationQuestion organizationQuestion);
    IEnumerable<Announcement> GetAnnouncementsFromPanel(Guid panelId);
    Task AddNewAnnouncement(string title, string description, PanelClass panel);
    OrganizationClass GetOrganizationWithEverythingFromOrganizationId(Guid organizationId);
}