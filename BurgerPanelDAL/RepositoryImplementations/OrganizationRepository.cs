using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OrganizationRepository(BurgerPanelDbContext context)
    : BaseRepository<OrganizationClass>(context), IOrganizationRepository
{
    /// <summary>
    /// Reads an organization from the current logged in 
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <returns>An organization that includes it OrganizationUsers</returns>
    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId)
    {
        return await DbSet.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).Where(tenant =>
                tenant.TenantId.Equals(tenantId) && tenant.OrganizationUsers.Any(ou => ou.User.Id.Equals(userId.ToString())))
            .ToListAsync();
    }

    /// <summary>
    /// Reads one organization that is not active and has the given organizationId. Tenant is not checked.
    /// </summary>
    /// <param name="id"></param>
    /// <returns>One organization with the ContactPerson (AKA organization owner)</returns>
    public async Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id)
    {
        return await DbSet.Include(o => o.ContactPersoon).IgnoreQueryFilters().AsNoTracking()
            .SingleOrDefaultAsync(o => o.OrganizationId == id && !o.IsActive);
    }
    
    /// <summary>
    /// Reads all organizations, not filtered by tenant, together with there contact person.
    /// </summary>
    /// <returns>All organizations with their ContactPerson (organization owner)</returns>
    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson()
    {
        return await DbSet.Include(o => o.ContactPersoon).Where(o => !o.IsActive).IgnoreQueryFilters().AsNoTracking()
            .ToListAsync();
    }
    
    /// <summary>
    /// Reads all of the documents for a tenant.
    /// </summary>
    /// <param name="tenantId"></param>
    /// <returns>An IEnumerable of document</returns>
    public async Task<IEnumerable<Document>> ReadDocumentsForTenantAsync(string tenantId)
    {
        return await Context.Documents.Include(document => document.Panel)
            .Where(doc => doc.Panel.TenantId.Equals(tenantId)).ToListAsync();
    }

    /// <summary>
    /// Creates a document
    /// </summary>
    /// <param name="document"></param>
    /// <returns>The newly created Document</returns>
    public async Task<Document> CreateDocumentToPanelAsync(Document document)
    {
        var result = await Context.Documents.AddAsync(document);
        await Context.SaveChangesAsync();
        return result.Entity;
    }
    
    /// <summary>
    /// Reads the amount of documents in a tenant.
    /// </summary>
    /// <returns>The amount of documents</returns>
    public async Task<int> ReadAmountOfDocumentsAsync()
    {
        return await Context.Documents.CountAsync();
    }

    /// <summary>
    /// Returns a document read by the document id
    /// </summary>
    /// <param name="documentId"></param>
    /// <returns>A single document</returns>
    public async ValueTask<Document?> ReadDocumentByIdAsync(Guid documentId)
    {
        return await Context.Documents.FindAsync(documentId);
    }
    
    /// <summary>
    /// Delets a document by its id
    /// </summary>
    /// <param name="documentId"></param>
    /// <returns>Whether the delete operation succeeded or not</returns>
    public async Task<bool> RemoveDocumentById(Guid documentId)
    {
        Context.Documents
            .Remove((await Context.Documents.FindAsync(documentId))!);
        return await Context.SaveChangesAsync() > 0;
    }
    
    /// <summary>
    /// Returns the organization that the user is assigned too. Can be null.
    /// </summary>
    /// <param name="user"></param>
    /// <returns>The organization that the user is assigned too</returns>
    public OrganizationClass? ReadOrganizationFromUser(UserClass user)
    {
        return Context.Organizations.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).SingleOrDefault(orgUser => orgUser.OrganizationUsers.Any(a => a.User == user));
    }
    
    /// <summary>
    /// Updates the document
    /// </summary>
    /// <param name="document"></param>
    /// <returns>Whether the update succeeded</returns>
    public async Task<bool> UpdateDocumentAsync(Document document)
    {
        Context.Documents.Update(document);
        return await Context.SaveChangesAsync() > 0;
    }
}