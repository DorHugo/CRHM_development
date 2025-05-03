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
    private IOrganizationRepository _organizationRepositoryImplementation;

    public OrganizationRepository(BurgerPanelDbContext context) : base(context)
    {
    }


    public async Task<List<OrganizationClass>> GetOrganizationFromTenantAndUser(string tenantId, Guid userId)
    {
        return await _dbSet.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).Where(tenant =>
                tenant.TenantId == tenantId && tenant.OrganizationUsers.Any(ou => ou.User.Id.Equals(userId.ToString())))
            .ToListAsync();
    }

    public async Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPerson(Guid id)
    {
        return await _dbSet.Include(o => o.ContactPersoon).IgnoreQueryFilters().AsNoTracking()
            .SingleOrDefaultAsync(o => o.OrganizationId == id && !o.IsActive);
    }

    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson()
    {
        return await _dbSet.Include(o => o.ContactPersoon).Where(o => !o.IsActive).IgnoreQueryFilters().AsNoTracking()
            .ToListAsync();
    }

    public OrganizationClass? ReadFirstOrganization()
    {
        return _dbSet
            .FirstOrDefault();
    }

    public async Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId)
    {
        return await _context.Documents.Include(document => document.Panel)
            .Where(doc => doc.Panel.TenantId.Equals(tenantId)).ToListAsync();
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
        return _context.Organizations.SingleOrDefault(OrgUser => OrgUser.OrganizationUsers.Any(a => a.User == user));
    }
}