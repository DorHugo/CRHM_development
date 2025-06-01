using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerImplementations;

public class OrganizationManager(
    IOrganizationRepository repository,
    IPanelManager panelManager,
    IOptionManager optionManager)
    : BaseManager<OrganizationClass, IOrganizationRepository>(repository), IOrganizationManager
{
    /// <summary>
    ///     Creates a new OrganizationAnswerQuestion
    /// </summary>
    /// <param name="organizationId"></param>
    /// <param name="questionId"></param>
    /// <param name="optionId"></param>
    /// <returns>Whether the add succeeded or not</returns>
    public async Task<bool> AddOrganizationAnswerQuestionAsync(Guid organizationId, Guid questionId, Guid optionId)
    {
        var organizationAnswerQuestion = new OrganizationAnswerQuestion
        {
            Organization = (await GetByIdAsync(organizationId))!,
            Question = await GetOrganizationQuestionByGuidAsync(questionId),
            Option = await optionManager.GetOrganizationOptionByGuid(optionId)
        };

        return await Repository.CreateOrganizationAnswerQuestion(organizationAnswerQuestion);
    }

    /// <summary>
    ///     Gets an organization with its answers and questions
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task<OrganizationClass?> GetOrganizationClassByIdWithAnswerQuestions(Guid id)
    {
        return Repository.ReadOrganizationClassByIdWithAnswerQuestionsAsync(id);
    }

    /// <summary>
    ///     Gets an organization question
    /// </summary>
    /// <param name="id"></param>
    /// <returns>An OrganizationQuestion</returns>
    public Task<OrganizationQuestion> GetOrganizationQuestionByGuidAsync(Guid id)
    {
        return Repository.ReadOrganizationQuestionByGuidAsync(id);
    }

    /// <summary>
    ///     Removes all the OrganizationAnswerQuestions of an organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>Whether to delete succeeded or not</returns>
    public async Task<bool> ClearOrganizationAnswerQuestionsFromOrganizationAsync(Guid organizationId)
    {
        return await Repository.ClearOrganizationAnswerQuestionsFromOrganizationAsync(organizationId);
    }

    /// <summary>
    ///     Returns an IEnumerable of OrganizationQuestion with its options
    /// </summary>
    /// <returns>An IEnumerable of OrganizationQuestion</returns>
    public Task<IEnumerable<OrganizationQuestion>> GetOrganizationQuestionsWithOptions()
    {
        return Repository.ReadOrganizationQuestionsWithOptionsAsync();
    }

    /// <summary>
    ///     Gets an organization with its contact person
    /// </summary>
    /// <param name="id"></param>
    /// <returns>An Organization (nullable)</returns>
    public Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id)
    {
        return Repository.ReadOrganizationThatIsNotActiveWithContactPersonAsync(id);
    }

    /// <summary>
    ///     gets all organizations with their contact person
    /// </summary>
    /// <returns>An IEnumerable of Organization</returns>
    public Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson()
    {
        return Repository.ReadOrganizationsThatAreNotActiveWithContactPersonAsync();
    }

    /// <summary>
    ///     Adds a document to a panel
    /// </summary>
    /// <param name="title"></param>
    /// <param name="data"></param>
    /// <param name="fileType"></param>
    /// <param name="panelId"></param>
    /// <param name="createdAt"></param>
    /// <param name="visibility"></param>
    /// <returns>The newly added document</returns>
    public Document AddDocumentToPanel(string title, byte[] data, string? fileType, Guid panelId, DateTime createdAt,
        Visibility visibility)
    {
        if (createdAt == default || createdAt.Kind != DateTimeKind.Utc)
            createdAt = DateTime.UtcNow;

        var document = new Document
        {
            Title = title,
            Data = data,
            FileType = fileType,
            PanelId = panelId,
            CreatedAt = createdAt,
            Visibility = visibility,
            Panel = panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult()!
        };
        return Repository.CreateDocumentToPanelAsync(document).GetAwaiter().GetResult();
    }

    /// <summary>
    ///     Deletes a document
    /// </summary>
    /// <param name="documentId"></param>
    public void DeleteDocumentById(Guid documentId)
    {
        Repository.RemoveDocumentById(documentId).GetAwaiter().GetResult();
    }

    /// <summary>
    ///     returns an organization from a tenant and a user
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <returns>An IEnumerable of organization from a tenant</returns>
    public Task<IEnumerable<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId)
    {
        return Repository.ReadOrganizationFromTenantAndUserAsync(tenantId, userId);
    }

    /// <summary>
    ///     returns the organization from a user
    /// </summary>
    /// <param name="user"></param>
    /// <returns>An organization (nullable)</returns>
    public Task<OrganizationClass?> GetOrganizationFromUser(UserClass user)
    {
        return Repository.ReadOrganizationFromUserAsync(user);
    }

    /// <summary>
    ///     Updates an OrganizationQuestion
    /// </summary>
    /// <param name="organizationQuestion"></param>
    public async Task ChangeOrganizationQuestionAsync(OrganizationQuestion organizationQuestion)
    {
        await Repository.UpdateOrganizationQuestionAsync(organizationQuestion);
    }

    /// <summary>
    ///     Gets the announcements from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of Announcement</returns>
    public Task<IEnumerable<Announcement>> GetAnnouncementsFromPanel(Guid panelId)
    {
        return Repository.ReadAnnoucementsFromPanelAsync(panelId);
    }

    /// <summary>
    ///     Adds a new Announcement in the database
    /// </summary>
    /// <param name="title"></param>
    /// <param name="description"></param>
    /// <param name="panel"></param>
    /// <returns>A task (nothing)</returns>
    public Task AddNewAnnouncement(string title, string description, PanelClass panel)
    {
        var newAnnouncement = new Announcement(title, description, DateOnly.FromDateTime(DateTime.UtcNow), panel);

        return Repository.CreateNewAnnouncementAsync(newAnnouncement);
    }

    /// <summary>
    ///     Gets the organization with all navigation properties
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An Organization (nullable)</returns>
    public Task<OrganizationClass?> GetOrganizationWithEverythingFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadOrganizationWithEverythingFromOrganizationIdAsync(organizationId);
    }

    public OrganizationClass GetOrganizationFromPanel(Guid panelId)
    {
        return Repository.ReadOrganizationFromPanel(panelId);
    }

    public async Task<bool> DeleteOrganizationAsync(OrganizationClass organizationClass)
    {
        return await Repository.DeleteAsync(organizationClass);
    }

    /// <summary>
    ///     Updates an existing document
    /// </summary>
    /// <param name="document"></param>
    public async Task ChangeDocumentAsync(Document document)
    {
        await Repository.UpdateDocumentAsync(document);
    }

    /// <summary>
    ///     Gets the amount of documents in a panel
    /// </summary>
    /// <returns>the amount of documents</returns>
    public Task<IEnumerable<Document>> GetDocumentsForPanel(Guid panelId)
    {
        return Repository.ReadDocumentsForPanelAsync(panelId);
    }

    /// <summary>
    ///     Gets a document by document id
    /// </summary>
    /// <param name="documentId"></param>
    /// <returns>A document</returns>
    public ValueTask<Document?> GetDocumentById(Guid documentId)
    {
        return Repository.ReadDocumentByIdAsync(documentId);
    }
}