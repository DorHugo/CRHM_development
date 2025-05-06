using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    PanelClass GetByName(string test);
    PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId);
    PanelClass GetPanelFromPanelLidByUser(UserClass? user);
    Enquete? GetEnqueteFromPanelId(Guid PanelId);
    Enquete? GetEnqueteById(Guid enqueteId);
    void AddEnquete(Enquete enquete);
    void ChangeEnquete(Enquete enquete);
    PanelClass GetPanelFromEnquete(Guid enqueteEnqueteId);
    void SendMailsTooPanelParticipants(PanelClass panel, string subject, string body);

    IEnumerable<Document> GetDocumentsFromPanel(Guid PanelId);
    IEnumerable<Recommendation> GetRecommendations();
    Document GetProjectPaginaDocumentFromPanelId(Guid PanelId);
    void DeleteRecommendation(Guid recommendationId);
    IEnumerable<Recommendation> GetRecommendationsForPanel(Guid PanelId);
    PanelClass AddRecommendationToPanel(Recommendation recommendation, PanelClass panelPanel);
}