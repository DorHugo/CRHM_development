using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OrganizationRepository(BurgerPanelDbContext context) : BaseRepository<OrganizationClass>(context), IOrganizationRepository
{
    public async Task<OrganizationQuestion> ReadOrganizationQuestionByGuidAsync(Guid id)
    {
        return await Context.OrganizationQuestions.SingleAsync(oq => oq.Id.Equals(id));
    }

    public async Task<OrganizationClass?> ReadOrganizationClassByIdWithAnswerQuestionsAsync(Guid id)
    {
        return await DbSet.Include(o => o.QuestionsAndAnswers).ThenInclude(oo => oo.Question)
            .Include(o => o.QuestionsAndAnswers).ThenInclude(oo => oo.Option)
            .SingleOrDefaultAsync(o => o.OrganizationId.Equals(id));
    }
    
    public async Task<bool> CreateOrganizationAnswerQuestion(OrganizationAnswerQuestion organizationAnswerQuestion)
    {
        await Context.OrganizationAnswerQuestions.AddAsync(organizationAnswerQuestion);
        return await Context.SaveChangesAsync() > 0;
    }
    
    public async Task<bool> ClearOrganizationAnswerQuestionsFromOrganization(Guid organizationId)
    {
        Context.OrganizationAnswerQuestions.RemoveRange(Context.OrganizationAnswerQuestions.Where(oaq => oaq.Organization.OrganizationId.Equals(organizationId)));
        return await Context.SaveChangesAsync() > 0;
    }
    
    public async Task<IEnumerable<OrganizationQuestion>> ReadOrganizationQuestionsWithOptionsAsync()
    {
        return await Context.OrganizationQuestions.Include(oq => oq.Options).ToListAsync();
    }

    /// <summary>
    /// Reads an organization from the current logged in 
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <returns>An organization that includes it OrganizationUsers</returns>
    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId)
    {
        return await DbSet.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).Where(tenant =>
                tenant.TenantId == tenantId && tenant.OrganizationUsers.Any(ou => ou.User.Id.Equals(userId.ToString())))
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
    /// Reads all the documents for a tenant.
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
    
    

    public async Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId)
    {
        return await Context.Documents.Include(document => document.Panel)
            .Where(doc => doc.Panel.TenantId.Equals(tenantId)).ToListAsync();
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
    /// Deletes a document by its id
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

    public async Task<bool> UpdateOrganizationQuestionAsync(OrganizationQuestion organizationQuestion)
    {
        Context.OrganizationQuestions.Update(organizationQuestion);
        return await Context.SaveChangesAsync() > 0;
    }

    public Task<Document> CreateDocumentToPanel(Document document)
    {
        throw new NotImplementedException();
    }

    public Task<int> ReadAmountOfDocuments()
    {
        throw new NotImplementedException();
    }

    public Document ReadDocumentById(Guid documentId)
    {
        throw new NotImplementedException();
    }

    public void UpdateDocument(Document document)
    {
        throw new NotImplementedException();
    }

    public void UpdateOrganizationQuestion(OrganizationQuestion organizationQuestion)
    {
        throw new NotImplementedException();
    }

    public async Task<IEnumerable<Document>> ReadDocumentsForPanel(Guid panelId)
    {
        return await Context.Documents.Include(d => d.Panel).Where(p => p.Panel.PanelId == panelId).ToListAsync();
    }

    public IEnumerable<Announcement> ReadAnnoucementsFromPanel(Guid panelId)
    {
        return Context.Announcements.Where(a => a.Panel.PanelId == panelId);
    }

    public Task CreateNewAnnouncement(Announcement newAnnouncement)
    {
        Context.Announcements.AddAsync(newAnnouncement);
        return Context.SaveChangesAsync();
    }

    public OrganizationClass ReadOrganizationWithEverythingFromOrganizationId(Guid organizationId)
    {
        return Context.Organizations
            .Include(org => org.ContactPersoon)
            .Include(org => org.OrganizationUsers)
            .ThenInclude(ou => ou.User)
            .SingleOrDefault(org => org.OrganizationId == organizationId)!;
    }
}