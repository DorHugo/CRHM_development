using System.Collections;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelRepository : BaseRepository<PanelClass>, IPanelRepository
{
    public PanelRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public PanelClass ReadByName(string test)
    {
        return _context.Panels.Where(p => p.Topic == test).SingleOrDefault();
    }

    public IEnumerable<Recommendation> ReadRecommendations()
    {
        return _context.Recommendations;
    }
    
    public void CreateNewPanelParticipant(PanelParticipant panelParticipant)
    {
          _context.PanelParticipants.Add(panelParticipant);
          _context.SaveChanges();
          
    }
    
    public void CreateNewPanelRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Add(recommendation);
        _context.SaveChanges();
          
    }

    public void CreateVote(Vote vote)
    {
        _context.Votes.Add(vote);
        _context.SaveChanges();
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

    public IEnumerable<Vote> ReadVotesForRecommendation(Recommendation recommendation)
    {
        return _context.Votes.Where(v => v.RecommendationId == recommendation.RecommendationId);
    }

    public IEnumerable<Recommendation> ReadRecommendationsFromPanel(Guid panelId)
    {
        return _context.Recommendations.Where(r => r.PanelId == panelId).ToList();
    }
    

    public IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId)
    {
        return _context.Documents.Where(p => p.PanelId == panelId && p.Title!="ProjectPagina").ToList();
    }

    public Document ReadProjectPaginaDocumentFromPanelId(Guid panelId)
    {
        return _context.Documents.Where(p => p.PanelId == panelId && p.Title=="ProjectPagina").SingleOrDefault();
    }

    public async Task<bool> UpdateRecommendation(Recommendation recommendation)
    {
        _context.Recommendations.Update(recommendation);
        return await _context.SaveChangesAsync() > 0;
    }
}