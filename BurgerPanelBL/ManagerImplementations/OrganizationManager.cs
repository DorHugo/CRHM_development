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
    public async Task<bool> AddOrganizationAnswerQuestionAsync(Guid organizationId, Guid questionId, Guid optionId)
    {
        OrganizationAnswerQuestion organizationAnswerQuestion = new OrganizationAnswerQuestion();
        organizationAnswerQuestion.Organization = await GetByIdAsync(organizationId);        
        organizationAnswerQuestion.Question = await GetOrganizationQuestionByGuidAsync(questionId);
        organizationAnswerQuestion.Option = await optionManager.GetOrganizationOptionByGuid(optionId);
        
        return await Repository.CreateOrganizationAnswerQuestion(organizationAnswerQuestion);
    }

    public Task<OrganizationClass?> GetOrganizationClassByIdWithAnswerQuestionsAsync(Guid id)
    {
        return Repository.ReadOrganizationClassByIdWithAnswerQuestionsAsync(id);
    }

    public Task<OrganizationQuestion> GetOrganizationQuestionByGuidAsync(Guid id)
    {
        return Repository.ReadOrganizationQuestionByGuidAsync(id);
    }
    
    public Task<bool> ClearOrganizationAnswerQuestionsFromOrganization(Guid organizationId)
    {
        return Repository.ClearOrganizationAnswerQuestionsFromOrganization(organizationId);
    }

    public Task<IEnumerable<OrganizationQuestion>> GetOrganizationQuestionsWithOptions()
    {
        return Repository.ReadOrganizationQuestionsWithOptionsAsync();
    }

    public Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id)
    {
        return Repository.ReadOrganizationThatIsNotActiveWithContactPersonAsync(id);
    }
    
    /// <summary>
    /// gets all organizations with their contact person
    /// </summary>
    /// <returns>An IEnumerable of Organization</returns>
    public Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson()
    {
        return Repository.ReadOrganizationsThatAreNotActiveWithContactPerson();
    }
    
    /// <summary>
    /// Adds a document to a panel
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
        var document = new Document
        {
            Title = title,
            Data = data,
            FileType = fileType,
            PanelId = panelId,
            CreatedAt = createdAt,
            Visibility = visibility,
            Panel = panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult()
        };
        return Repository.CreateDocumentToPanelAsync(document).GetAwaiter().GetResult();
    }

    public Task<int> GetAmountOfDocuments()
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Deletes a document
    /// </summary>
    /// <param name="documentId"></param>
    public void DeleteDocumentById(Guid documentId)
    {
        Repository.RemoveDocumentById(documentId);
    }

    public void ChangeDocument(Document document)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// returns an organization from a tenant and a user
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <returns>An IEnumerable of organization from a tenant</returns>
    public Task<IEnumerable<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId)
    {
        return Repository.ReadOrganizationFromTenantAndUserAsync(tenantId, userId);
    }
    
    /// <summary>
    /// returns the organization from a user
    /// </summary>
    /// <param name="user"></param>
    /// <returns>An organization (nullable)</returns>
    public OrganizationClass? GetOrganizationFromUser(UserClass user)
    {
        return Repository.ReadOrganizationFromUser(user);
    }
    
    public async Task ChangeOrganizationQuestion(OrganizationQuestion organizationQuestion)
    {
        await Repository.UpdateOrganizationQuestionAsync(organizationQuestion);
    }

    public IEnumerable<Announcement> GetAnnouncementsFromPanel(Guid panelId)
    {
        return Repository.ReadAnnoucementsFromPanel(panelId);
    }

    public Task AddNewAnnouncement(string title, string description, PanelClass panel)
    {
        var newAnnouncement = new Announcement(title, description,DateOnly.FromDateTime(DateTime.UtcNow), panel);

        return Repository.CreateNewAnnouncement(newAnnouncement);
    }

    public OrganizationClass GetOrganizationWithEverythingFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadOrganizationWithEverythingFromOrganizationId(organizationId);
    }

    /// <summary>
    /// Updates an existing document
    /// </summary>
    /// <param name="document"></param>
    public async Task ChangeDocumentAsync(Document document)
    {
        await Repository.UpdateDocumentAsync(document);
    }

    /// <summary>
    /// Gets the amount of documents in a panel
    /// </summary>
    /// <returns>the amount of documents</returns>
    public Task<IEnumerable<Document>> GetDocumentsForPanel(Guid panelId)
    {
        return Repository.ReadDocumentsForPanel(panelId);
 
    }
    

    public IEnumerable<Document> GetAllDocumentsFromPanel(string tenantId)
    {
        return Repository.ReadDocumentsForTenant(tenantId).GetAwaiter().GetResult().ToList();
    }

    public Task<IEnumerable<Document>> GetDocumentsForTenant(string tenantId)
    {
        return Repository.ReadDocumentsForTenant(tenantId);
    }
    
    /// <summary>
    /// Gets a document by document id
    /// </summary>
    /// <param name="documentId"></param>
    /// <returns>A document</returns>
    public ValueTask<Document?> GetDocumentById(Guid documentId)
    {
        return Repository.ReadDocumentByIdAsync(documentId);
    }
}