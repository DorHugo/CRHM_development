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
    ///     Reads organizationQuestion by guid
    /// </summary>
    /// <param name="id"></param>
    /// <returns>An OrganizationQuestion</returns>
    public async Task<OrganizationQuestion> ReadOrganizationQuestionByGuidAsync(Guid id)
    {
        return await Context.OrganizationQuestions.SingleAsync(oq => oq.Id.Equals(id));
    }

    /// <summary>
    ///     Returns a single organization or null if it is not found with its answers and questions
    /// </summary>
    /// <param name="id"></param>
    /// <returns>An organizationClass (nullable)</returns>
    public async Task<OrganizationClass?> ReadOrganizationClassByIdWithAnswerQuestionsAsync(Guid id)
    {
        return await DbSet.Include(o => o.QuestionsAndAnswers).ThenInclude(oo => oo.Question)
            .Include(o => o.QuestionsAndAnswers).ThenInclude(oo => oo.Option)
            .SingleOrDefaultAsync(o => o.OrganizationId.Equals(id));
    }

    /// <summary>
    ///     Creates an OrganizationAnswerQuestion
    /// </summary>
    /// <param name="organizationAnswerQuestion"></param>
    /// <returns>Whether the creation succeeded or not</returns>
    public async Task<bool> CreateOrganizationAnswerQuestion(OrganizationAnswerQuestion organizationAnswerQuestion)
    {
        await Context.OrganizationAnswerQuestions.AddAsync(organizationAnswerQuestion);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Deletes all OrganizationAnswerQuestions from an organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>Whether the deletion succeeded or not</returns>
    public async Task<bool> ClearOrganizationAnswerQuestionsFromOrganizationAsync(Guid organizationId)
    {
        Context.OrganizationAnswerQuestions.RemoveRange(
            Context.OrganizationAnswerQuestions.Where(oaq => oaq.Organization.OrganizationId.Equals(organizationId)));
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Gets an IEnumerable of all OrganizationQuestion with its options
    /// </summary>
    /// <returns>An IEnumerable of OrganizationQuestion</returns>
    public async Task<IEnumerable<OrganizationQuestion>> ReadOrganizationQuestionsWithOptionsAsync()
    {
        return await Context.OrganizationQuestions.Include(oq => oq.Options).ToListAsync();
    }

    /// <summary>
    ///     Reads an organization from the current logged in
    /// </summary>
    /// <param name="tenantId"></param>
    /// <param name="userId"></param>
    /// <returns>An organization that includes it OrganizationUsers</returns>
    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId,
        Guid userId)
    {
        return await DbSet.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).Where(tenant =>
                tenant.TenantId == tenantId && tenant.OrganizationUsers.Any(ou => ou.User.Id.Equals(userId.ToString())))
            .ToListAsync();
    }

    /// <summary>
    ///     Reads one organization that is not active and has the given organizationId. Tenant is not checked.
    /// </summary>
    /// <param name="id"></param>
    /// <returns>One organization with the ContactPerson (AKA organization owner)</returns>
    public async Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id)
    {
        return await DbSet.Include(o => o.ContactPersoon).IgnoreQueryFilters().AsNoTracking()
            .SingleOrDefaultAsync(o => o.OrganizationId == id && !o.IsActive);
    }

    /// <summary>
    ///     Reads all organizations, not filtered by tenant, together with there contact person.
    /// </summary>
    /// <returns>All organizations with their ContactPerson (organization owner)</returns>
    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPersonAsync()
    {
        return await DbSet.Include(o => o.ContactPersoon).Where(o => !o.IsActive).IgnoreQueryFilters().AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    ///     Creates a document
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
    ///     Reads the amount of documents in a tenant.
    /// </summary>
    /// <returns>The amount of documents</returns>
    public async Task<int> ReadAmountOfDocumentsAsync()
    {
        return await Context.Documents.CountAsync();
    }

    /// <summary>
    ///     Returns a document read by the document id
    /// </summary>
    /// <param name="documentId"></param>
    /// <returns>A single document</returns>
    public async ValueTask<Document?> ReadDocumentByIdAsync(Guid documentId)
    {
        return await Context.Documents.FindAsync(documentId);
    }

    /// <summary>
    ///     Deletes a document by its id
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
    ///     Returns the organization that the user is assigned too. Can be null.
    /// </summary>
    /// <param name="user"></param>
    /// <returns>The organization that the user is assigned too</returns>
    public async Task<OrganizationClass?> ReadOrganizationFromUserAsync(UserClass user)
    {
        return await Context.Organizations.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User)
            .SingleOrDefaultAsync(orgUser => orgUser.OrganizationUsers.Any(a => a.User == user));
    }

    /// <summary>
    ///     Updates the document
    /// </summary>
    /// <param name="document"></param>
    /// <returns>Whether the update succeeded</returns>
    public async Task<bool> UpdateDocumentAsync(Document document)
    {
        Context.Documents.Update(document);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Updates an OrganizationQuestion
    /// </summary>
    /// <param name="organizationQuestion"></param>
    /// <returns>Whether the update succeeded or not</returns>
    public async Task<bool> UpdateOrganizationQuestionAsync(OrganizationQuestion organizationQuestion)
    {
        Context.OrganizationQuestions.Update(organizationQuestion);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Reads all documents for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of Document</returns>
    public async Task<IEnumerable<Document>> ReadDocumentsForPanelAsync(Guid panelId)
    {
        return await Context.Documents.Include(d => d.Panel).Where(p => p.Panel.PanelId == panelId).ToListAsync();
    }

    /// <summary>
    ///     Reads all announcements for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of Announcement</returns>
    public async Task<IEnumerable<Announcement>> ReadAnnoucementsFromPanelAsync(Guid panelId)
    {
        return await Context.Announcements.Include(p => p.Panel).Where(a => a.Panel.PanelId == panelId).ToListAsync();
    }

    /// <summary>
    ///     Creates a new announcement
    /// </summary>
    /// <param name="newAnnouncement"></param>
    /// <returns>A task (nothing)</returns>
    public Task CreateNewAnnouncementAsync(Announcement newAnnouncement)
    {
        Context.Announcements.AddAsync(newAnnouncement);
        return Context.SaveChangesAsync();
    }

    /// <summary>
    ///     Reads an organization from the database with all navigation properties
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An organization (nullable)</returns>
    public async Task<OrganizationClass?> ReadOrganizationWithEverythingFromOrganizationIdAsync(Guid organizationId)
    {
        return await Context.Organizations
            .Include(org => org.ContactPersoon)
            .Include(org => org.OrganizationUsers)
            .ThenInclude(ou => ou.User)
            .SingleOrDefaultAsync(org => org.OrganizationId == organizationId);
    }

    public OrganizationClass ReadOrganizationFromPanel(Guid panelId)
    {
        return Context.Panels.Include(p => p.Organization)
            .SingleOrDefault(p => p.PanelId == panelId)?.Organization;
    }
}