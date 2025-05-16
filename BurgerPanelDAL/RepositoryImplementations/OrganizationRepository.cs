using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OrganizationRepository : BaseRepository<OrganizationClass>, IOrganizationRepository
{
    public OrganizationRepository(BurgerPanelDbContext context) : base(context)
    {
    }


    public async Task<List<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId)
    {
        return await DbSet.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).Where(tenant =>
                tenant.TenantId == tenantId && tenant.OrganizationUsers.Any(ou => ou.User.Id.Equals(userId.ToString())))
            .ToListAsync();
    }

    public async Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id)
    {
        return await DbSet.Include(o => o.ContactPersoon).IgnoreQueryFilters().AsNoTracking()
            .SingleOrDefaultAsync(o => o.OrganizationId == id && !o.IsActive);
    }

    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson()
    {
        return await DbSet.Include(o => o.ContactPersoon).Where(o => !o.IsActive).IgnoreQueryFilters().AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId)
    {
        return await Context.Documents.Include(document => document.Panel)
            .Where(doc => doc.Panel.TenantId.Equals(tenantId)).ToListAsync();
    }

    
    public async Task<Document> CreateDocumentToPanel(Document document)
    {
        var result = await Context.Documents.AddAsync(document);
        await Context.SaveChangesAsync();
        return result.Entity;
    }

    public Task<int> ReadAmountOfDocuments()
    {
        return Context.Documents.CountAsync();
    }

    public Document ReadDocumentById(Guid documentId)
    {
        return Context.Documents.Find(documentId)!;
    }

    public void RemoveDocumentById(Guid documentId)
    {
        Context.Documents
            .Remove(Context.Documents.Find(documentId)!);
        Context.SaveChanges();
    }

    public OrganizationClass ReadOrganizationFromUser(UserClass user)
    {
        return Context.Organizations.SingleOrDefault(OrgUser => OrgUser.OrganizationUsers.Any(a => a.User == user));
    }

    public void UpdateDocument(Document document)
    {
        Context.Documents.Update(document);
        Context.SaveChanges();
    }
}