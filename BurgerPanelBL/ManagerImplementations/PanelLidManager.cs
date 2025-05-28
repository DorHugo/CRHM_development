using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerImplementations;

public class PanelLidManager(
    IPanelLidRepository repository
) : BaseManager<PanelClass, IPanelLidRepository>(repository), IPanelLidManager
{
    public IEnumerable<Facilitation> GetAllFacilitationsForPanelLid(Guid panelId)
    {
        return Repository.ReadAllFacilitationsForPanelLid(panelId);
    }

    public IEnumerable<Document> GetAllDocumentsForPanelLid(Guid panelId)
    {
        return Repository.ReadAllDocumentsForPanelLid(panelId);
    }

    public IEnumerable<Announcement> GetAllAnnouncementsForPanelLid(Guid panelId)
    {
        return Repository.ReadAllAnnouncementsForPanelLid(panelId);
    }

    public IEnumerable<Recommendation> GetAllRecommendationsForPanelLid(Guid panelId)
    {
        return Repository.ReadAllRecommendationsForPanelLid(panelId);
    }

    public Enquete? GetEnqueteForPanelLidUser(Guid panelId)
    {
        return Repository.ReadEnqueteForPanelLidUser(panelId);
    }
}