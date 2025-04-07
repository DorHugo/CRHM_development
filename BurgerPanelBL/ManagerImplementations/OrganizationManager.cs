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
    
    private readonly IOrganizationRepository _organizationRepository;
    public OrganizationManager(IOrganizationRepository repository, IOrganizationRepository organizationRepository) : base(repository)
    {
        _organizationRepository = organizationRepository;
    }

    public OrganizationClass GetFirstOrganization()
    {
        var result = _organizationRepository.ReadFirstOrganization();
        return result ?? throw new Exception("Organization not found");
    }

    public void AddDocumentToPanel(Document document, PanelClass panel)
    {
        Repository.CreateDocumentToPanel(document, panel);
    }

    public IEnumerable<Document> GetAllDocuments()
    {
        return _organizationRepository.ReadAllDocuments();
    }
    
    public Document GetDocumentById(Guid documentId)
    {
        return _organizationRepository.ReadDocumentById(documentId);
    }
}