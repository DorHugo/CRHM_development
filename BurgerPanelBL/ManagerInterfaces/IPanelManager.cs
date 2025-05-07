using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    PanelClass GetByName(string test);
    PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId);
    IEnumerable<Document> GetDocumentsFromPanel(Guid PanelId);
    IEnumerable<Recommendation> GetRecommendations();
    Document GetProjectPaginaDocumentFromPanelId(Guid PanelId);
    void DeleteRecommendation(Guid recommendationId);
    void UpdateRecommendation(Recommendation recommendation);
    IEnumerable<Recommendation> GetRecommendationsForPanel(Guid PanelId);
    Recommendation AddVoteToRecommendation(Vote vote, Recommendation recommendation);
    IEnumerable<Vote> GetVotesForRecommendation(Recommendation recommendation);
    PanelClass AddRecommendationToPanel(Recommendation recommendation, PanelClass panelPanel);
}