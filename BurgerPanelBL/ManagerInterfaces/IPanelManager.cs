using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    Task<int> GetAmountOfPanels();
    PanelClass GetByName(string test);
    Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId);
    PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationIdWithCodes(Guid organizationId);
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
    void AddTimeLine(Guid panelId,string title, string context, DateTime posttime,Guid? bindingId,string bindingName);
    PanelClass AddPanel(string topic, string objective, DateOnly startDate, DateOnly endDate,OrganizationClass org);
    IEnumerable<Phase> GetAllPhases();
    void AddPanelPhase(Phase phase, PanelClass panel);
    IEnumerable<PanelClass> GetPanelsFromOrganizationWithPanelPhases(Guid organizationId);
    Task<PanelClass?> GetPanelWithAllByIdAsync(Guid panelId);
}