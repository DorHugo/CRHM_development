using System.Reflection.Metadata;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore;
using BurgerPanelDomain.Recruitment;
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
        return await DbSet.CountAsync();
    }
    
    public IEnumerable<Document> ReadAllDocumentsFromPanel(Guid panelId)
    {
        return DbSet.Include(p => p.CurrentPhase).ThenInclude(p => p.Documents).SingleOrDefault(p => p.PanelId.Equals(panelId)).CurrentPhase.Documents;
    }
    
    public async Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId)
    {
        return await Context.Panels.Where(p => p.TenantId == tenantId).ToListAsync();
    }

    public PanelClass ReadByName(string test)
    {
        return Context.Panels.Where(p => p.Topic == test).SingleOrDefault();
    }

    public IEnumerable<Recommendation> ReadRecommendations()
    {
        return Context.Recommendations;
    }
    
    public void AddNewPanelParticipant(PanelParticipant panelParticipant)
    {
        Context.PanelParticipants.Add(panelParticipant);
        Context.SaveChanges();
        
    }
    
    public void AddNewPanelRecommendation(Recommendation recommendation)
    {
        Context.Recommendations.Add(recommendation);
        Context.SaveChanges();
          
    }

    public void RemoveRecommendation(Guid recommendationId)
    {
        Context.Recommendations.Remove(Context.Recommendations.Find(recommendationId)!);
        Context.SaveChanges();
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId)
    {
        return Context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToList();
    }

    public PanelClass ReadPanelFromPanelLidByUser(UserClass? user)
    {
        return Context.Panels.Include(e => e.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .Where(p => p.Participants.Any(participant => participant.User == user)).SingleOrDefault();
    }

    public Enquete? ReadEnqueteFromPanelId(Guid panelId)
    {
        return Context.Panels.
            Include(panelClass => panelClass.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefault(e => e.PanelId == panelId)?.Enquete;
    }

    public Enquete? ReadEnqueteById(Guid enqueteId)
    {
        return Context.Enquetes
            .Include(q => q.Questions)
            .ThenInclude(o => o.Options)
            .SingleOrDefault(e => e.EnqueteId == enqueteId);
    }

    public void CreateEnquete(Enquete enquete)
    {
        Context.Enquetes.Add(enquete);
        Context.SaveChanges();
    }
    public IEnumerable<Recommendation> ReadRecommendationsFromPanel(Guid panelId)
    {
        return Context.Recommendations.Where(r => r.PanelId == panelId).ToList();
    }
    

    public void UpdateEnquete(Enquete enquete)
    {
        Context.Enquetes.Update(enquete);
        Context.SaveChanges();
    }

    public PanelClass ReadPanelFromEnquete(Guid enqueteEnqueteId)
    {
        return Context.Panels
            .Include(p => p.Participants)
            .ThenInclude(u => u.User)
            .Include(r => r.Enquete)
            .SingleOrDefault(e => e.Enquete.EnqueteId == enqueteEnqueteId);
    }

    public IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId)
    {
        return Context.Documents.Where(p => p.PanelId == panelId && p.Title!="ProjectPagina").ToList();
    }

    public Document ReadProjectPaginaDocumentFromPanelId(Guid panelId)
    {
        return Context.Documents.Where(p => p.PanelId == panelId && p.Title=="ProjectPagina").SingleOrDefault();
    }
}