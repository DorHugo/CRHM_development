using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class PanelManager : BaseManager<PanelClass, IPanelRepository>, IPanelManager
{
    public PanelManager(IPanelRepository repository) : base(repository)
    {
    }

    public PanelClass GetByName(string test)
    {
        return Repository.ReadByName(test);
    }

    public IEnumerable<Recommendation> GetRecommendations()
    {
        return Repository.ReadRecommendations();
    }

    public PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel)
    {
        Repository.CreateNewPanelParticipant(panelParticipant);
         panelPanel.Participants.Add(panelParticipant);
         Repository.UpdateAsync(panelPanel);
         return panelPanel;
    }

    public PanelClass AddRecommendationToPanel(Recommendation recommendation, PanelClass panelPanel)
    {
        Repository.CreateNewPanelRecommendation(recommendation);
        panelPanel.Recommendations.Add(recommendation);
        Repository.UpdateAsync(panelPanel);
        return panelPanel;
    }

    public Recommendation AddVoteToRecommendation(Vote vote, Recommendation recommendation)
    {
        Repository.CreateVote(vote);
        recommendation.Votes.Add(vote);
        Repository.UpdateRecommendation(recommendation);
        return recommendation;
    }

    public void DeleteRecommendation(Guid recommendationId)
    {
        Repository.RemoveRecommendation(recommendationId);
    }

    public void UpdateRecommendation(Recommendation recommendation)
    {
        Repository.UpdateRecommendation(recommendation);
    }

    public IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationId(organizationId);
    }
    

    public IEnumerable<Document> GetDocumentsFromPanel(Guid PanelId)
    {
        return Repository.ReadDocumentsFromPanel(PanelId);
    }

    public Document GetProjectPaginaDocumentFromPanelId(Guid PanelId)
    {
        return Repository.ReadProjectPaginaDocumentFromPanelId(PanelId);
    }

    public IEnumerable<Recommendation> GetRecommendationsForPanel(Guid PanelId)
    {
       return Repository.ReadRecommendationsFromPanel(PanelId);
    }

    public IEnumerable<Vote> GetVotesForRecommendation(Recommendation recommendation)
    {
        return Repository.ReadVotesForRecommendation(recommendation);
    }
}

