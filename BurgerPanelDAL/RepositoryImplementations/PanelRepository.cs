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

    public void RemoveRecommendation(Guid recommendationId)
    {
        _context.Recommendations.Remove(_context.Recommendations.Find(recommendationId)!);
        _context.SaveChanges();
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId)
    {
        return _context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToList();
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
}