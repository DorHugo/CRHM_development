using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelLidManager : IManager<PanelClass>
{
    IEnumerable<Facilitation> GetAllFacilitationsForPanelLid(Guid panelId);
    IEnumerable<Document>  GetAllDocumentsForPanelLid(Guid panelId);
    IEnumerable<Announcement>  GetAllAnnouncementsForPanelLid(Guid panelId);
    IEnumerable<Recommendation>  GetAllRecommendationsForPanelLid(Guid panelId);
    Enquete? GetEnqueteForPanelLidUser(Guid panelId);
}