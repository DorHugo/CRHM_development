using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    Task SaveToDoItemChanges(PanelPhase panelPhase);
    Task<int> GetAmountOfPanels();
    Task<PanelClass?> GetPanelWithAllById(Guid panelId);
    Task<PanelClass?> GetPanelWithParticipantsByTopic(string test);
    Task<IEnumerable<PanelClass>> GetPanelsForTenant(string tenantId);
    Task<PanelClass> AddUserToPanelAsync(bool isAnonymous, UserClass user, PanelClass panel);
    Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationIdWithCodes(Guid organizationId);
    Task<PanelClass?> GetPanelFromPanelLidByUser(UserClass? user);
    Enquete? GetEnqueteFromPanelId(Guid panelId);
    Task<Enquete?> GetEnqueteById(Guid enqueteId);

    Task<PanelClass?> GetPanelWithAllAndEnquete(Guid panelId, bool published, List<Question> questions,
        DateOnly startDate, DateOnly? endDate);

    void ChangeEnquete(Enquete enquete);
    Task<PanelClass?> GetPanelFromEnquete(Guid enqueteEnqueteId);
    void SendMailsTooPanelParticipantsAsync(PanelClass panel, string subject, string body);

    Task<Recommendation?> GetRecommendationWithPanelById(Guid recommendationId);
    Task RemoveRecommendationAsync(Guid recommendationId);

    Task<PanelClass> AddRecommendationToPanelAsync(string title, string description, DateTime dueDate, List<Vote> votes,
        PanelClass panel, string visibility, bool isFinished);


    Task<IEnumerable<Document>> GetDocumentsFromPanel(Guid panelId);
    Task<IEnumerable<Recommendation>> GetRecommendations();
    Task<Document?> GetProjectPaginaDocumentFromPanelId(Guid panelId);
    Task UpdateRecommendation(Recommendation recommendation);
    Task<IEnumerable<Recommendation>> GetRecommendationsForPanel(Guid panelId);
    Task<Enquete?> AddEnqueteAsync(bool published, List<Question> questions, DateOnly startDate, DateOnly? endDate, PanelClass panel);

    Task<Recommendation> AddVoteToRecommendationAsync(VoteType voted, Guid recommendationId, Guid userId,
        string? comment, Recommendation recommendation);

    Task<IEnumerable<Vote>> GetVotesForRecommendation(Recommendation recommendation);
    Task<PanelClass?> GetPanelWithPhasesAndTasks(Guid panelId);
    Task<IEnumerable<PhaseToDoItems>> GetToDoItemsFromPanelPhase(PanelPhase currentPhase);
    void ChangePanelPhase(PanelPhase currentPhase);
    Task AddPhaseToDoItemAsync(ToDoItems todoItem, PanelPhase currentPhase);
    Task<IEnumerable<TimeLine>> GetTimeLineFromPanelId(Guid panelId);

    Task AddTimeLine(Guid panelId, string title, string context, DateTime posttime, Guid? bindingId,
        string? bindingName);

    Task<PanelClass> AddPanelAsync(string topic, string objective, DateOnly startDate, DateOnly endDate,
        OrganizationClass org);

    Task<IEnumerable<Phase>> GetAllPhases();
    void AddPanelPhase(Phase phase, PanelClass panel);
    Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationWithPanelPhases(Guid organizationId);
    Task<PanelClass?> GetPanelWithAllByIdAsync(Guid panelId);
    Task<PanelClass?> GetPanelForProjectPagina(Guid panelId);
    Task<IEnumerable<PanelClass>> GetFirs15PanelsWithOrganizationAndPhases();
    IEnumerable<PanelParticipant> GetPanelParticipantsFromPanelId(Guid panelId);
    void DeleteTimeLine(Guid timelineid);
    void DeleteAnnouncement(Guid announcementId);
}