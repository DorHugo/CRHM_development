using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OrganizationRepository : BaseRepository<OrganizationClass>, IOrganizationRepository
{
    public OrganizationRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public OrganizationClass? ReadFirstOrganization()
    {
        return _context.Organizations
            .FirstOrDefault();
    }

    public void CreateDocumentToPanel(Document document, PanelClass panel)
    {
        document.PanelId = panel.PanelId;
        _context.Documents.Add(document);
        _context.SaveChanges();
    }
    
}