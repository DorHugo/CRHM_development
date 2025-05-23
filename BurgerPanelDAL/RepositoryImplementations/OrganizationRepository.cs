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
    
    public async Task<OrganizationQuestion> ReadOrganizationQuestionByGuidAsync(Guid id)
    {
        return await _context.OrganizationQuestions.SingleAsync(oq => oq.Id.Equals(id));
    }

    public async Task<OrganizationClass?> ReadOrganizationClassByIdWithAnswerQuestionsAsync(Guid id)
    {
        return await _dbSet.Include(o => o.QuestionsAndAnswers).ThenInclude(oo => oo.Question)
            .Include(o => o.QuestionsAndAnswers).ThenInclude(oo => oo.Option)
            .SingleOrDefaultAsync(o => o.OrganizationId.Equals(id));
    }
    
    public async Task<bool> CreateOrganizationAnswerQuestion(OrganizationAnswerQuestion organizationAnswerQuestion)
    {
        await _context.OrganizationAnswerQuestions.AddAsync(organizationAnswerQuestion);
        return await _context.SaveChangesAsync() > 0;
    }
    
    public async Task<bool> ClearOrganizationAnswerQuestionsFromOrganization(Guid organizationId)
    {
        _context.OrganizationAnswerQuestions.RemoveRange(_context.OrganizationAnswerQuestions.Where(oaq => oaq.Organization.OrganizationId.Equals(organizationId)));
        return await _context.SaveChangesAsync() > 0;
    }
    
    public async Task<IEnumerable<OrganizationQuestion>> ReadOrganizationQuestionsWithOptionsAsync()
    {
        return await _context.OrganizationQuestions.Include(oq => oq.Options).ToListAsync();
    }

    public async Task<List<OrganizationClass>> ReadOrganizationFromTenantAndUserAsync(string tenantId, Guid userId)
    {
        return await _dbSet.Include(o => o.OrganizationUsers).ThenInclude(ou => ou.User).Where(tenant =>
                tenant.TenantId == tenantId && tenant.OrganizationUsers.Any(ou => ou.User.Id.Equals(userId.ToString())))
            .ToListAsync();
    }

    public async Task<OrganizationClass?> ReadOrganizationThatIsNotActiveWithContactPersonAsync(Guid id)
    {
        return await _dbSet.Include(o => o.ContactPersoon).IgnoreQueryFilters().AsNoTracking()
            .SingleOrDefaultAsync(o => o.OrganizationId == id && !o.IsActive);
    }

    public async Task<IEnumerable<OrganizationClass>> ReadOrganizationsThatAreNotActiveWithContactPerson()
    {
        return await _dbSet.Include(o => o.ContactPersoon).Where(o => !o.IsActive).IgnoreQueryFilters().AsNoTracking()
            .ToListAsync();
    }
    
    public async Task<Document> CreateDocumentToPanel(Document document)
    {
        var result = await _context.Documents.AddAsync(document);
        await _context.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<IEnumerable<Document>> ReadDocumentsForTenant(string tenantId)
    {
        return await _context.Documents.Include(document => document.Panel)
            .Where(doc => doc.Panel.TenantId.Equals(tenantId)).ToListAsync();
    }

    
    public Task<int> ReadAmountOfDocuments()
    {
        return _context.Documents.CountAsync();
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

    public void UpdateDocument(Document document)
    {
        _context.Documents.Update(document);
        _context.SaveChanges();
    }

    public void UpdateOrganizationQuestion(OrganizationQuestion organizationQuestion)
    {
        _context.OrganizationQuestions.Update(organizationQuestion);
        _context.SaveChanges();
        _context.ChangeTracker.Clear();
    }

    public async Task<IEnumerable<Document>> ReadDocumentsForPanel(Guid panelId)
    {
        return await _context.Documents.Include(d => d.Panel).Where(p => p.Panel.PanelId == panelId).ToListAsync();
    }
}