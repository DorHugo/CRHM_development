using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelLidRepository : IRepository<PanelClass>
{
    IEnumerable<Facilitation> ReadAllFacilitationsForPanelLid(Guid panelId);
    IEnumerable<Document> ReadAllDocumentsForPanelLid(Guid panelId);
    IEnumerable<Announcement> ReadAllAnnouncementsForPanelLid(Guid panelId);
    IEnumerable<Recommendation> ReadAllRecommendationsForPanelLid(Guid panelId);
    Enquete? ReadEnqueteForPanelLidUser(Guid panelId);
}