using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerImplementations;

public class OrganizationManager : BaseManager<OrganizationClass, IOrganizationRepository>, IOrganizationManager
{
    private readonly IPanelManager _panelManager;

    public OrganizationManager(IOrganizationRepository repository, IPanelManager panelManager) : base(repository)
    {
        _panelManager = panelManager;
    }


    public Task<OrganizationClass?> GetOrganizationWithContactPerson(Guid id)
    {
        return Repository.ReadOrganizationThatIsNotActiveWithContactPersonAsync(id);
    }

    public Task<IEnumerable<OrganizationClass>> GetAllOrganizationsWithContactPerson()
    {
        return Repository.ReadOrganizationsThatAreNotActiveWithContactPerson();
    }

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
            Panel = _panelManager.GetByIdAsync(panelId).GetAwaiter().GetResult()
        };
        return Repository.CreateDocumentToPanel(document).GetAwaiter().GetResult();
    }

    public void DeleteDocumentById(Guid documentId)
    {
        Repository.RemoveDocumentById(documentId);
    }

    public Task<List<OrganizationClass>> GetOrganizationFromTenant(string tenantId, Guid userId)
    {
        return Repository.ReadOrganizationFromTenantAndUserAsync(tenantId, userId);
    }

    public OrganizationClass GetOrganizationFromUser(UserClass user)
    {
        return Repository.ReadOrganizationFromUser(user);
    }

    public void ChangeDocument(Document document)
    {
        Repository.UpdateDocument(document);
    }
    public Task<int> GetAmountOfDocuments()
    {
        return Repository.ReadAmountOfDocuments();
    }

    public IEnumerable<Document> GetAllDocumentsFromPanel(string tenantId)
    {
        return Repository.ReadDocumentsForTenant(tenantId).GetAwaiter().GetResult().ToList();
    }

    public Task<IEnumerable<Document>> GetDocumentsForTenant(string tenantId)
    {
        return Repository.ReadDocumentsForTenant(tenantId);
    }

    public Document GetDocumentById(Guid documentId)
    {
        return Repository.ReadDocumentById(documentId);
    }
}