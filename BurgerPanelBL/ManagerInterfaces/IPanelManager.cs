using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    Task<int> GetAmountOfPanels();
    Task<PanelClass?> GetPanelWithAllById(Guid panelId);
    Task<PanelClass?> GetPanelWithParticipantsByTopic(string test);
    Task<IEnumerable<PanelClass>> GetPanelsForTenant(string tenantId);
    Task<PanelClass> AddUserToPanelAsync(bool isAnonymous, UserClass user, PanelClass panel);
    Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationIdWithCodes(Guid organizationId);
    Task<PanelClass> GetPanelFromPanelLidByUser(UserClass? user);
    Enquete? GetEnqueteFromPanelId(Guid panelId);
    Task<Enquete?> GetEnqueteById(Guid enqueteId);
    Task<PanelClass?> GetPanelWithAllAndEnquete(Guid panelId, bool published, List<Question> questions, DateOnly startDate, DateOnly? endDate);
    void ChangeEnquete(Enquete enquete);
    Task<PanelClass?> GetPanelFromEnquete(Guid enqueteEnqueteId);
    void SendMailsTooPanelParticipantsAsync(PanelClass panel, string subject, string body);

    Task<IEnumerable<Document>> GetDocumentsFromPanel(Guid PanelId);
    Task<IEnumerable<Recommendation>> GetRecommendations();
    Task<Recommendation?> GetRecommendationWithPanelById(Guid recommendationId);
    Task<Document?> GetProjectPaginaDocumentFromPanelId(Guid PanelId);
    Task RemoveRecommendationAsync(Guid recommendationId);
    Task<IEnumerable<Recommendation>> GetRecommendationsForPanel(Guid PanelId);

    Task<PanelClass> AddRecommendationToPanelAsync(string title, string description, DateTime dueDate,
        IEnumerable<Vote> votes, PanelClass panel);

    IEnumerable<Document> GetDocumentsFromPanel(Guid PanelId);
    IEnumerable<Recommendation> GetRecommendations();
    Document GetProjectPaginaDocumentFromPanelId(Guid PanelId);
    void DeleteRecommendation(Guid recommendationId);
    void UpdateRecommendation(Recommendation recommendation);
    IEnumerable<Recommendation> GetRecommendationsForPanel(Guid PanelId);
    Recommendation AddVoteToRecommendation(Vote vote, Recommendation recommendation);
    IEnumerable<Vote> GetVotesForRecommendation(Recommendation recommendation);
    PanelClass AddRecommendationToPanel(Recommendation recommendation, PanelClass panelPanel);
    PanelClass GetPanelWithPhasesAndTasks(Guid panelId);
    IEnumerable<PhaseToDoItems> GetToDoItemsFromPanelPhase(PanelPhase currentPhase);
    void ChangePanelPhase(PanelPhase currentPhase);
    void AddPhaseToDoItem(ToDoItems todoItem, PanelPhase currentPhase);
    IEnumerable<TimeLine>? GetTimeLineFromPanelId(Guid panelId);
    void AddTimeLine(Guid panelId);
}