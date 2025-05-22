using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;
using Document = BurgerPanelDomain.ContentManagement.Document;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelRepository : BaseRepository<PanelClass>, IPanelRepository
{
    public PanelRepository(BurgerPanelDbContext context) : base(context)
    {
        return await DbSet.Include(p => p.Participants).Include(p => p.Recommendations).Include(p => p.Enquete)
            .Include(p => p.Organization).Include(p => p.CurrentPhase).Include(p => p.Phases)
            .SingleOrDefaultAsync(p => p.PanelId.Equals(panelId));
    }

    /// <summary>
    /// Returns the amount of panels in a tenant.
    /// </summary>
    /// <returns>The amount of panels in a tenant</returns>
    public async Task<int> GetAmountOfPanelsAsync()
    {
        return await DbSet.CountAsync();
    }
    
    /// <summary>
    /// Reads all the documents in a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>Returns all the documents in a panel</returns>
    public IEnumerable<Document> ReadAllDocumentsFromPanel(Guid panelId)
    {
        return DbSet.Include(p => p.CurrentPhase).ThenInclude(p => p!.Documents)
            .Single(p => p.PanelId.Equals(panelId)).CurrentPhase!.Documents;
    }
    
    /// <summary>
    /// Returns all of the panels for a tenant
    /// </summary>
    /// <param name="tenantId"></param>
    /// <returns></returns>
    public async Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId)
    {
        return await Context.Panels.Where(p => p.TenantId == tenantId).ToListAsync();
    }

    /// <summary>
    /// Returns the panel that corresponds with the name
    /// </summary>
    /// <param name="topic"></param>
    /// <returns>A single Panel (nullable)</returns>
    public async Task<PanelClass?> ReadByTopicWithParticipantsAsync(string topic)
    {
        return await Context.Panels.Include(p => p.Participants).FirstOrDefaultAsync(p => p.Topic == topic);
    }
    
    /// <summary>
    /// gets all recommendations
    /// </summary>
    /// <returns>An IEnumerable of Recommendation</returns>
    public async Task<IEnumerable<Recommendation>> ReadRecommendationsAsync()
    {
        return await Context.Recommendations.ToListAsync();
    }

    public Task<Recommendation?> ReadRecommendationWithPanelById(Guid recommendationId)
    {
        return Context.Recommendations.Include(r => r.Panel).SingleOrDefaultAsync(r => r.RecommendationId.Equals(recommendationId));
    }

    /// <summary>
    /// Adds a new PanelParticipant
    /// </summary>
    /// <param name="panelParticipant"></param>
    /// <returns>Returns whether the panelParticipant was succesfully added</returns>
    public async Task<bool> CreateNewPanelParticipantAsync(PanelParticipant panelParticipant)
    {
        Context.PanelParticipants.Add(panelParticipant);
        return await Context.SaveChangesAsync() > 0;
    }
    
    /// <summary>
    /// Adds a new recommendation to a panel
    /// </summary>
    /// <param name="recommendation"></param>
    /// <returns>Returns whether the recommendation was added too the database</returns>
    public async Task<bool> CreateNewPanelRecommendationAsync(Recommendation recommendation)
    {
        Context.Recommendations.Add(recommendation);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    /// Deletes a recommendation
    /// </summary>
    /// <param name="recommendationId"></param>
    /// <returns>Returns whether the delete operation succeeded</returns>
    public async Task<bool> DeleteRecommendationAsync(Guid recommendationId)
    public PanelClass ReadPanelWithPhasesAndTasks(Guid panelId)
    {
        return _context.Panels.Include(ph => ph.Phases)
            .ThenInclude(p => p.PhaseToDoItems)
            .ThenInclude(p => p.ToDoItems)
            .Include(ph => ph.Phases)
            .ThenInclude(p => p.Phase)
            .ThenInclude(p => p.PhaseTasks)
            .SingleOrDefault(p => p.PanelId == panelId);
    }

    public IEnumerable<PhaseToDoItems> ReadToDoItemsFromPanelPhase(PanelPhase currentPhase)
    {
        return _context.PhaseToDoItems
            .Include(td => td.ToDoItems)
            .Where(p => p.PanelPhase.Phase.PhaseId == currentPhase.Phase.PhaseId && 
                        p.PanelPhase.Panel.PanelId == currentPhase.Panel.PanelId)
            .ToList();
    }

    public void ChangePanelPhase(PanelPhase currentPhase)
    {
        _context.Update(currentPhase);
        _context.SaveChanges();
    }

    public void CreatePhaseToDoItem(PhaseToDoItems phasetoDoItem)
    {
        _context.PhaseToDoItems.Add(phasetoDoItem);
        _context.SaveChanges();
    }

    public IEnumerable<TimeLine>? ReadTimeLineFromPanelId(Guid panelId)
    {
        return _context.TimeLines.Where(tl => tl.Panel.PanelId == panelId).ToList();
    }

    public void CreateTimeLine(TimeLine newTimeLine)
    {
        _context.TimeLines.Add(newTimeLine);
        _context.SaveChanges();
    }

    public void RemoveRecommendation(Guid recommendationId)
    {
        Context.Recommendations.Remove((await Context.Recommendations.FindAsync(recommendationId))!);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    /// Returns all panels from an organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of panels from an organization</returns>
    public async Task<IEnumerable<PanelClass>> ReadPanelsFromOrganizationIdAsync(Guid organizationId)
    {
        return await Context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToListAsync();
    }

    /// <summary>
    /// Returns a panel that a user is registered for (in a panelLid role)
    /// </summary>
    /// <param name="user"></param>
    /// <returns>The panel that the user is participating in</returns>
    public async Task<PanelClass> ReadPanelFromPanelLidByUserAsync(UserClass? user)
    {
        return await Context.Panels
            .Include(e => e.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options).SingleOrDefaultAsync(p => p.Participants.Any(participant => participant.User == user));
    }
    
    /// <summary>
    /// Returns the enquete from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An Enquete (nullable)</returns>
    public Enquete? ReadEnqueteFromPanelId(Guid panelId)
    {
        return Context.Panels.Include(panelClass => panelClass.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefault(e => e.PanelId == panelId)?.Enquete;
    }

    /// <summary>
    /// Returns an enquete by ID
    /// </summary>
    /// <param name="enqueteId"></param>
    /// <returns>An enquete</returns>
    public async Task<Enquete?> ReadEnqueteByIdAsync(Guid enqueteId)
    {
        return await Context.Enquetes
            .Include(q => q.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefaultAsync(e => e.EnqueteId == enqueteId);
    }

    /// <summary>
    /// Adds a new Enquete in the database
    /// </summary>
    /// <param name="enquete"></param>
    /// <returns>Whether the add operation succeeded</returns>
    public async Task<bool> CreateEnqueteAsync(Enquete enquete)
    public async Task<bool> UpdateRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Update(recommendation);
        return await _context.SaveChangesAsync() > 0;
    }

    public void AddVote(Vote vote)
    {
        _context.Votes.Add(vote);
        _context.SaveChanges();
    }

    
    public void CreateEnquete(Enquete enquete)
    {
        var entity = Context.Enquetes.Add(enquete);
        return (await Context.SaveChangesAsync()) > 0;
    }

    /// <summary>
    /// returns all of the recommendations for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of Recommendation</returns>
    public async Task<IEnumerable<Recommendation>> ReadRecommendationsFromPanelAsync(Guid panelId)
    {
        return await Context.Recommendations.Where(r => r.PanelId == panelId).ToListAsync();
    }

    /// <summary>
    /// Updates an enquete
    /// </summary>
    /// <param name="enquete"></param>
    /// <returns>Returns whether the update succeeded or not</returns>
    public async Task<bool> UpdateEnqueteAsync(Enquete enquete)
    {
        Context.Enquetes.Update(enquete);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    /// Reads the panel that is coupled on an enquete
    /// </summary>
    /// <param name="enqueteId"></param>
    /// <returns>The panel that is linked too an enquete</returns>
    public async Task<PanelClass?> ReadPanelFromEnqueteAsync(Guid enqueteId)
    {
        return await Context.Panels
            .Include(p => p.Participants)
            .ThenInclude(u => u.User)
            .Include(r => r.Enquete)
            .SingleOrDefaultAsync(e => e.Enquete.EnqueteId == enqueteId);
    }
    
    public IEnumerable<Vote> ReadVotesForRecommendation(Recommendation recommendation)
    {
        return _context.Votes.Where(v => v.RecommendationId == recommendation.RecommendationId);
    }
    
    public IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId)

    /// <summary>
    /// Returns all the documents for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>Returns the documents from a panel</returns>
    public async Task<IEnumerable<Document>> ReadDocumentsFromPanelAsync(Guid panelId)
    {
        return await Context.Documents.Where(p => p.PanelId == panelId && p.Title != "ProjectPagina").ToListAsync();
    }

    /// <summary>
    /// Reads the document that has to be displayed on a projectpagina from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A single document that can be displayed on the ProjectPagina (nullable)</returns>
    public async Task<Document?> ReadProjectPaginaDocumentFromPanelIdAsync(Guid panelId)
    {
        return await Context.Documents.SingleOrDefaultAsync(p => p.PanelId == panelId && p.Title == "ProjectPagina");
    }
}