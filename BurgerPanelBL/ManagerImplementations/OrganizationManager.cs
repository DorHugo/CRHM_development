using System.Reflection.Emit;
using System.Security.Principal;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerImplementations;

public class OrganizationManager : BaseManager<OrganizationClass, IOrganizationRepository>, IOrganizationManager
{
    
    public OrganizationManager(IOrganizationRepository repository) : base(repository)
    {
    }

    public OrganizationClass GetFirstOrganization()
    {
        var result = Repository.ReadFirstOrganization();
        return result ?? throw new Exception("Organization not found");
    }

    public void AddDocumentToPanel(Document document, PanelClass panel)
    {
        Repository.CreateDocumentToPanel(document, panel);
    }

    public void DeleteDocumentById(Guid documentId)
    {
        Repository.RemoveDocumentById(documentId);
    }

    public OrganizationClass GetOrganizationFromUser(UserClass user)
    {
        return Repository.ReadOrganizationFromUser(user);
    }

    public IEnumerable<Document> GetAllDocuments()
    {
        return Repository.ReadAllDocuments()?.ToList() ?? new List<Document>();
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