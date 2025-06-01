using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    Task<OrganizationClass?> GetOrganizationClassByIdWithAnswerQuestions(Guid id);
    Task<OrganizationQuestion> GetOrganizationQuestionByGuidAsync(Guid id);
    Task<bool> AddOrganizationAnswerQuestionAsync(Guid organizationId, Guid questionId, Guid optionId);
    Task<bool> ClearOrganizationAnswerQuestionsFromOrganizationAsync(Guid organizationId);
    Task<IEnumerable<OrganizationQuestion>> GetOrganizationQuestionsWithOptions();
    Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id);
    Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson();

    Document AddDocumentToPanel(string title, byte[] data, string? fileType, Guid panelId, DateTime createdAt,
        Visibility visibility);

    ValueTask<Document?> GetDocumentById(Guid documentId);
    void DeleteDocumentById(Guid documentId);
    Task<IEnumerable<Document>> GetDocumentsForPanel(Guid panelId);
    Task ChangeDocumentAsync(Document document);
    Task<IEnumerable<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId);
    Task<OrganizationClass?> GetOrganizationFromUser(UserClass user);
    Task ChangeOrganizationQuestionAsync(OrganizationQuestion organizationQuestion);
    Task<IEnumerable<Announcement>> GetAnnouncementsFromPanel(Guid panelId);
    Task AddNewAnnouncement(string title, string description, PanelClass panel);
    Task<OrganizationClass?> GetOrganizationWithEverythingFromOrganizationId(Guid organizationId);
    OrganizationClass GetOrganizationFromPanel(Guid panelId);
    Task<bool> DeleteOrganizationAsync(OrganizationClass organizationClass);
}