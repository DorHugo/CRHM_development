using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelLidRepository (BurgerPanelDbContext context)  : BaseRepository<PanelClass>(context), IPanelLidRepository
{
    public IEnumerable<Facilitation> ReadAllFacilitationsForPanelLid(Guid panelId)
    {
        return Context.Facilitations.Where(x => x.PanelId == panelId);
    }

    public IEnumerable<Document> ReadAllDocumentsForPanelLid(Guid panelId)
    {
        return Context.Documents.Where(x => x.PanelId == panelId && x.Visibility != Visibility.Prive);
    }

    public IEnumerable<Announcement> ReadAllAnnouncementsForPanelLid(Guid panelId)
    {
        return Context.Announcements.Where(x => x.Panel.PanelId == panelId);
    }

    public IEnumerable<Recommendation> ReadAllRecommendationsForPanelLid(Guid panelId)
    {
        return Context.Recommendations.Where(x => x.Panel.PanelId == panelId && x.Visibility != "Prive");
    }

    public Enquete? ReadEnqueteForPanelLidUser(Guid panelId)
    {
        return Context.Panels.Include(e => e.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .FirstOrDefault(p => p.PanelId == panelId)?.Enquete;
    }
}