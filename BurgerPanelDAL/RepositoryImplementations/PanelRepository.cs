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
    }

    public async Task<int> GetAmountOfPanelsAsync()
    {
        return await _dbSet.CountAsync();
    }
    
    public IEnumerable<Document> ReadAllDocumentsFromPanel(Guid panelId)
    {
        return _context.Documents.Where(doc => doc.PanelId == panelId);
    }
    
    public async Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId)
    {
        return await _context.Panels.Where(p => p.TenantId == tenantId).ToListAsync();
    }

    public PanelClass ReadByName(string test)
    {
        return _context.Panels.Where(p => p.Topic == test).SingleOrDefault();
    }

    public IEnumerable<Recommendation> ReadRecommendations()
    {
        return _context.Recommendations;
    }
    
    public void AddNewPanelParticipant(PanelParticipant panelParticipant)
    {
        _context.PanelParticipants.Add(panelParticipant);
        _context.SaveChanges();
        
    }
    
    public void AddNewPanelRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Add(recommendation);
        _context.SaveChanges();
          
    }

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
        return _context.TimeLines.Include(d => d.Document)
            .Include(f => f.Facilitation)
            .Include(v => v.PanelPhase)
            .ThenInclude(p => p.Phase)
            .Where(tl => tl.Panel.PanelId == panelId).ToList();
    }

    public void CreateTimeLine(TimeLine newTimeLine)
    {
        _context.TimeLines.Add(newTimeLine);
        _context.SaveChanges();
    }

    public Facilitation? GetFacilitationById(Guid bindingId)
    {
        return _context.Facilitations.SingleOrDefault(f => f.FacilitationId == bindingId);
    }

    public Document? GetDocumentById(Guid bindingId)
    {
        return _context.Documents.SingleOrDefault(f => f.DocumentId == bindingId);
    }

    public PanelPhase? GetPanelPhaseById(Guid bindingId, Guid panelPanelId)
    {
        return _context.PanelPhases.SingleOrDefault(f => f.Phase.PhaseId == bindingId && f.Panel.PanelId == panelPanelId);
    }

    public IEnumerable<Phase> ReadAllPhases()
    {
        return _context.Phases.ToList();
    }

    public void CreatePanelPhase(PanelPhase phaseToAdd)
    {
        _context.PanelPhases.Add(phaseToAdd);
        _context.SaveChanges();
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationWithPanelPhases(Guid organizationId)
    {
        return _context.Panels
            .Include(p => p.Phases)
            .ThenInclude(p => p.Phase)
            .Where(p => p.Organization.OrganizationId == organizationId);
    }

    public Task<PanelClass?> ReadPanelWithAllByIdAsync(Guid panelId)
    {
        return _context.Panels.Include(p => p.Participants)
            .Include(p => p.Recommendations)
            .Include(p => p.Enquete)
            .Include(p => p.Organization)
            .Include(p => p.Phases)
            .SingleOrDefaultAsync(p => p.PanelId.Equals(panelId));
    }

    public void RemoveRecommendation(Guid recommendationId)
    {
        _context.Recommendations.Remove(_context.Recommendations.Find(recommendationId)!);
        _context.SaveChanges();
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId)
    {
        return _context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToList();
    }

    public PanelClass ReadPanelFromPanelLidByUser(UserClass? user)
    {
        return _context.Panels.Include(e => e.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .Where(p => p.Participants.Any(participant => participant.User == user)).SingleOrDefault();
    }

    public Enquete? ReadEnqueteFromPanelId(Guid panelId)
    {
        return _context.Panels.
            Include(panelClass => panelClass.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefault(e => e.PanelId == panelId)?.Enquete;
    }

    public Enquete? ReadEnqueteById(Guid enqueteId)
    {
        return _context.Enquetes
            .Include(q => q.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefault(e => e.EnqueteId == enqueteId);
    }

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
        _context.Enquetes.Add(enquete);
        _context.SaveChanges();
    }
    public IEnumerable<Recommendation> ReadRecommendationsFromPanel(Guid panelId)
    {
        return _context.Recommendations.Where(r => r.PanelId == panelId).ToList();
    }
    

    public void UpdateEnquete(Enquete enquete)
    {
        _context.Enquetes.Update(enquete);
        _context.SaveChanges();
    }

    public PanelClass ReadPanelFromEnquete(Guid enqueteEnqueteId)
    {
        return _context.Panels
            .Include(p => p.Participants)
            .ThenInclude(u => u.User)
            .Include(r => r.Enquete)
            .SingleOrDefault(e => e.Enquete.EnqueteId == enqueteEnqueteId);
    }
    
    public IEnumerable<Vote> ReadVotesForRecommendation(Recommendation recommendation)
    {
        return _context.Votes.Where(v => v.RecommendationId == recommendation.RecommendationId);
    }
    
    public IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId)
    {
        return _context.Documents.Where(p => p.PanelId == panelId && p.Title!="ProjectPagina").ToList();
    }

    public Document ReadProjectPaginaDocumentFromPanelId(Guid panelId)
    {
        return _context.Documents.Where(p => p.PanelId == panelId && p.Title=="ProjectPagina").SingleOrDefault();
    }
}