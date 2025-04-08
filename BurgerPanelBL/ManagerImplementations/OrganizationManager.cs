using System.Reflection.Emit;
using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;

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

    public IEnumerable<Document> GetAllDocuments()
    {
        return Repository.ReadAllDocuments()?.ToList() ?? new List<Document>();
    }
    
    public Document GetDocumentById(Guid documentId)
    {
        return Repository.ReadDocumentById(documentId);
    }
}