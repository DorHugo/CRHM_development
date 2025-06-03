using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;
using Document = BurgerPanelDomain.ContentManagement.Document;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelRepository(BurgerPanelDbContext context) : BaseRepository<PanelClass>(context), IPanelRepository
{
    /// <summary>
    ///     Reads a panel with all its navigation properties by id
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A Panel (nullable)</returns>
    public async Task<PanelClass?> ReadPanelWithAllByIdAsync(Guid panelId)
    {
        return await DbSet.Include(p => p.Participants).Include(p => p.Recommendations).Include(p => p.Enquete)
            .Include(p => p.Organization).Include(p => p.Phases)
            .SingleOrDefaultAsync(p => p.PanelId.Equals(panelId));
    }

    /// <summary>
    ///     Returns the amount of panels in a tenant.
    /// </summary>
    /// <returns>The amount of panels in a tenant</returns>
    public async Task<int> GetAmountOfPanelsAsync()
    {
        return await DbSet.CountAsync();
    }

    /// <summary>
    ///     Reads all the documents in a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>Returns all the documents in a panel</returns>
    public async Task<IEnumerable<Document>> ReadAllDocumentsFromPanelAsync(Guid panelId)
    {
        return await Context.Documents.Where(x => x.PanelId == panelId).ToListAsync();
    }

    /// <summary>
    ///     Returns all the panels for a tenant
    /// </summary>
    /// <param name="tenantId"></param>
    /// <returns>An IEnumerable of PanelClass</returns>
    public async Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId)
    {
        return await Context.Panels.ToListAsync();
    }

    /// <summary>
    ///     Returns the panel that corresponds with the name
    /// </summary>
    /// <param name="topic"></param>
    /// <returns>A single Panel (nullable)</returns>
    public async Task<PanelClass?> ReadByTopicWithParticipantsAsync(string topic)
    {
        return await Context.Panels.Include(p => p.Participants).FirstOrDefaultAsync(p => p.Topic == topic);
    }

    /// <summary>
    ///     gets all recommendations
    /// </summary>
    /// <returns>An IEnumerable of Recommendation</returns>
    public async Task<IEnumerable<Recommendation>> ReadRecommendationsAsync()
    {
        return await Context.Recommendations.Include(p => p.Panel).ToListAsync();
    }

    /// <summary>
    ///     Reads a single recommendation with its panel
    /// </summary>
    /// <param name="recommendationId"></param>
    /// <returns>A recommendation (nullable)</returns>
    public async Task<Recommendation?> ReadRecommendationWithPanelByIdAsync(Guid recommendationId)
    {
        return await Context.Recommendations.Include(r => r.Panel)
            .SingleOrDefaultAsync(r => r.RecommendationId.Equals(recommendationId));
    }

    /// <summary>
    ///     Adds a new PanelParticipant
    /// </summary>
    /// <param name="panelParticipant"></param>
    /// <returns>Returns whether the panelParticipant was succesfully added</returns>
    public async Task<bool> CreateNewPanelParticipantAsync(PanelParticipant panelParticipant)
    {
        Context.PanelParticipants.Add(panelParticipant);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Adds a new recommendation to a panel
    /// </summary>
    /// <param name="recommendation"></param>
    /// <returns>Returns whether the recommendation was added to the database</returns>
    public async Task<bool> CreateNewPanelRecommendationAsync(Recommendation recommendation)
    {
        Context.Recommendations.Add(recommendation);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Deletes a recommendation
    /// </summary>
    /// <param name="recommendationId"></param>
    /// <returns>Returns whether the delete operation succeeded</returns>
    public async Task<bool> DeleteRecommendationAsync(Guid recommendationId)
    {
        var recommendation = await Context.Recommendations.FindAsync(recommendationId);
        if (recommendation is null) return false;
        Context.Recommendations.Remove(recommendation);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Returns a single panel with its phases and tasks
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A PanelClass (nullable)</returns>
    public async Task<PanelClass?> ReadPanelWithPhasesAndTasksAsync(Guid panelId)
    {
        return await Context.Panels.Include(ph => ph.Phases)
            .ThenInclude(p => p.PhaseToDoItems)
            .ThenInclude(p => p.ToDoItems)
            .Include(ph => ph.Phases)
            .ThenInclude(p => p.Phase)
            .ThenInclude(p => p.PhaseTasks)
            .SingleOrDefaultAsync(p => p.PanelId == panelId);
    }

    /// <summary>
    ///     Returns the ToDoItems of a panelPhase
    /// </summary>
    /// <param name="currentPhase"></param>
    /// <returns>An IEnumerable of ToDoItems</returns>
    public async Task<IEnumerable<PhaseToDoItems>> ReadToDoItemsFromPanelPhaseAsync(PanelPhase currentPhase)
    {
        return await Context.PhaseToDoItems
            .Include(td => td.ToDoItems)
            .Where(p => p.PanelPhase.Phase.PhaseId == currentPhase.Phase.PhaseId &&
                        p.PanelPhase.Panel.PanelId == currentPhase.Panel.PanelId)
            .ToListAsync();
    }

    /// <summary>
    ///     Updates a PanelPhase
    /// </summary>
    /// <param name="currentPhase"></param>
    /// <returns>Whether the update succeeded or not</returns>
    public async Task<bool> UpdatePanelPhaseAsync(PanelPhase currentPhase)
    {
        Context.Update(currentPhase);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Updates the ToDoItems of a panelPhase
    /// </summary>
    /// <param name="panelPhase"></param>
    public async Task SaveToDoItemChanges(PanelPhase panelPhase)
    {
        var panelPhaseFromDb = await Context.PanelPhases.FindAsync(panelPhase.Panel.PanelId, panelPhase.Phase.PhaseId);
        if (panelPhaseFromDb is not null)
            panelPhaseFromDb.PhaseToDoItems = panelPhase.PhaseToDoItems;

        await Context.SaveChangesAsync();
    }

    /// <summary>
    ///     Creates a PhaseToDoItem
    /// </summary>
    /// <param name="phasetoDoItem"></param>
    public async Task<bool> CreatePhaseToDoItem(PhaseToDoItems phasetoDoItem)
    {
        await Context.PhaseToDoItems.AddAsync(phasetoDoItem);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Reads the timeline for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of TimeLine</returns>
    public Task<PanelClass?> ReadPanelForProjectPagina(Guid panelId)
    {
        return Context.Panels
            .Include(p => p.Phases).ThenInclude(p => p.Phase) //Voor currentPhase name te vinden
            .Include(p => p.Organization).ThenInclude(p => p.ContactPersoon) //Voor organisatie naam en contact persoon
            .SingleOrDefaultAsync(p => p.PanelId == panelId);
    }

    /// <summary>
    ///     Reads the first 10 panels with its organization and panelphases
    /// </summary>
    /// <returns>An IEnumerable of Panel</returns>
    public async Task<IEnumerable<PanelClass>> ReadFirst10PanelsWithOrganizationAndPanelPhasesAsync()
    {
        return await Context.Panels.Take(15).Include(p => p.Organization).Include(p => p.Phases)
            .ThenInclude(p => p.Phase)
            .IgnoreQueryFilters().ToListAsync();
    }

    public IEnumerable<PanelParticipant> ReadPanelParticipantsFromPanelId(Guid panelId)
    {
        return Context.PanelParticipants.Where(p => p.Panel.PanelId == panelId).ToList();
    }

    public void RemoveTimeLine(Guid timelineid)
    {
        var timeline = Context.TimeLines.Find(timelineid);
        if (timeline != null)
        {
            Context.TimeLines.Remove(timeline);
            Context.SaveChanges();
        }
    }

    public void RemoveAnnouncement(Guid announcementId)
    {
        var announcement = Context.Announcements.Find(announcementId);
        if (announcement != null)
        {
            Context.Announcements.Remove(announcement);
            Context.SaveChanges();
        }
    }

    public async Task<IEnumerable<TimeLine>> ReadTimeLineFromPanelIdAsync(Guid panelId)
    {
        return await Context.TimeLines.Include(p => p.Panel).Where(tl => tl.Panel.PanelId == panelId).ToListAsync();
    }

    /// <summary>
    ///     Creates a new timeline
    /// </summary>
    /// <param name="newTimeLine"></param>
    public async Task<bool> CreateTimeLineAsync(TimeLine newTimeLine)
    {
        await Context.TimeLines.AddAsync(newTimeLine);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Returns all panels from an organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of panels from an organization</returns>
    public async Task<IEnumerable<PanelClass>> ReadPanelsFromOrganizationIdAsync(Guid organizationId)
    {
        return await Context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToListAsync();
    }

    /// <summary>
    ///     Gets a facilitation by its id
    /// </summary>
    /// <param name="bindingId"></param>
    /// <returns>A facilitation (nullable)</returns>
    public async Task<Facilitation?> GetFacilitationByIdAsync(Guid bindingId)
    {
        return await Context.Facilitations.FindAsync(bindingId);
    }

    /// <summary>
    ///     Returns a document by its id
    /// </summary>
    /// <param name="bindingId"></param>
    /// <returns>A document (nullable)</returns>
    public async Task<Document?> GetDocumentByIdAsync(Guid bindingId)
    {
        return await Context.Documents.FindAsync(bindingId);
    }

    /// <summary>
    ///     Gets a panelPhase by the panel id and phase id
    /// </summary>
    /// <param name="bindingId">Phase id</param>
    /// <param name="panelId">panel id</param>
    /// <returns>A single PanelPhase</returns>
    public async Task<PanelPhase?> GetPanelPhaseByIdAsync(Guid bindingId, Guid panelId)
    {
        return await Context.PanelPhases.SingleOrDefaultAsync(f =>
            f.Phase.PhaseId == bindingId && f.Panel.PanelId == panelId);
    }

    /// <summary>
    ///     Reads all phases
    /// </summary>
    /// <returns>an IEnumerbale of Phase</returns>
    public async Task<IEnumerable<Phase>> ReadAllPhasesAsync()
    {
        return await Context.Phases.ToListAsync();
    }

    /// <summary>
    ///     Creates a new PanelPhase
    /// </summary>
    /// <param name="phaseToAdd"></param>
    /// <returns>Whether the new panelPhase was successfully made</returns>
    public async Task<bool> CreatePanelPhaseAsync(PanelPhase phaseToAdd)
    {
        await Context.PanelPhases.AddAsync(phaseToAdd);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Reads all panels from an organization with its panelPhases
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of Panel</returns>
    public async Task<IEnumerable<PanelClass>> ReadPanelsFromOrganizationWithPanelPhases(Guid organizationId)
    {
        return await Context.Panels
            .Include(p => p.Phases)
            .ThenInclude(p => p.Phase)
            .Where(p => p.Organization.OrganizationId == organizationId).ToListAsync();
    }

    /// <summary>
    ///     Returns a panel that a user is registered for (in a panelLid role)
    /// </summary>
    /// <param name="user"></param>
    /// <returns>The panel that the user is participating in</returns>
    public async Task<PanelClass?> ReadPanelFromPanelLidByUserAsync(UserClass? user)
    {
        return await Context.Panels
            .SingleOrDefaultAsync(p => p.Participants.Any(participant => participant.User == user));
    }

    /// <summary>
    ///     Returns the enquete from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An Enquete (nullable)</returns>
    public Enquete? ReadEnqueteFromPanelId(Guid panelId)
    {
        return Context.Panels.Include(panelClass => panelClass.Enquete)
            .ThenInclude(q => q!.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefault(e => e.PanelId == panelId)?.Enquete;
    }

    /// <summary>
    ///     Returns an enquete by Id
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
    ///     Adds a new Enquete in the database
    /// </summary>
    /// <param name="enquete"></param>
    /// <returns>Whether the add operation succeeded</returns>
    public async Task<bool> CreateEnqueteAsync(Enquete enquete)
    {
        Context.Enquetes.Add(enquete);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Updates a recommendation
    /// </summary>
    /// <param name="recommendation"></param>
    /// <returns>Whether the update succeeded or not</returns>
    public async Task<bool> UpdateRecommendationAsync(Recommendation recommendation)
    {
        Context.Recommendations.Update(recommendation);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Creates a new vote
    /// </summary>
    /// <param name="vote"></param>
    public async Task<bool> AddVote(Vote vote)
    {
        await Context.Votes.AddAsync(vote);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     returns all the recommendations for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of Recommendation</returns>
    public async Task<IEnumerable<Recommendation>> ReadRecommendationsFromPanelAsync(Guid panelId)
    {
        return await Context.Recommendations.Include(r => r.Votes).Where(r => r.PanelId == panelId).ToListAsync();
    }

    /// <summary>
    ///     Updates an enquete
    /// </summary>
    /// <param name="enquete"></param>
    /// <returns>Returns whether the update succeeded or not</returns>
    public async Task<bool> UpdateEnqueteAsync(Enquete enquete)
    {
        Context.Enquetes.Update(enquete);
        return await Context.SaveChangesAsync() > 0;
    }

    /// <summary>
    ///     Reads the panel that is coupled on an enquete
    /// </summary>
    /// <param name="enqueteId"></param>
    /// <returns>The panel that is linked to an enquete</returns>
    public async Task<PanelClass?> ReadPanelFromEnqueteAsync(Guid enqueteId)
    {
        return await Context.Panels
            .Include(p => p.Participants)
            .ThenInclude(u => u.User)
            .Include(r => r.Enquete)
            .SingleOrDefaultAsync(e => e.Enquete!.EnqueteId == enqueteId);
    }

    /// <summary>
    ///     Reads the votes for a recommendation
    /// </summary>
    /// <param name="recommendation"></param>
    /// <returns>An IEnumerable of Vote</returns>
    public async Task<IEnumerable<Vote>> ReadVotesForRecommendationAsync(Recommendation recommendation)
    {
        return await Context.Votes.Where(v => v.RecommendationId == recommendation.RecommendationId).ToListAsync();
    }

    /// <summary>
    ///     Returns all the documents for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>Returns the documents from a panel</returns>
    public async Task<IEnumerable<Document>> ReadDocumentsFromPanelAsync(Guid panelId)
    {
        return await Context.Documents.Where(p => p.PanelId == panelId && p.Title != "ProjectPagina").ToListAsync();
    }

    /// <summary>
    ///     Reads the document that has to be displayed on a projectpagina from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A single document that can be displayed on the ProjectPagina (nullable)</returns>
    public async Task<Document?> ReadProjectPaginaDocumentFromPanelIdAsync(Guid panelId)
    {
        return await Context.Documents.SingleOrDefaultAsync(p => p.PanelId == panelId && p.Title == "ProjectPagina");
    }
}