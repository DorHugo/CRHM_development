using System.Security.Principal;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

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

    public async Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId)
    {
        return await _context.Documents.Include(document => document.Panel).Where(doc => doc.Panel.TenantId.Equals(tenantId)).ToListAsync();
    }

    public void CreateDocumentToPanel(Document document, PanelClass panel)
    {
        document.PanelId = panel.PanelId;
        _context.Documents.Add(document);
        _context.SaveChanges();
    }

    public IEnumerable<Document> ReadAllDocuments()
    {
        return _context.Documents.ToList();
    }
    
    public Document ReadDocumentById(Guid documentId)
    {
        return _context.Documents.Find(documentId)!;
    }
    
    public void RemoveDocumentById(Guid documentId)
    {
        _context.Documents
            .Remove(_context.Documents.Find(documentId)!);
        _context.SaveChanges();
    }

    public OrganizationClass ReadOrganizationFromUser(UserClass user)
    {
        return _context.Organizations.SingleOrDefault(OrgUser => OrgUser.OrganizationUsers.Any(a => a.User==user));
    }
}