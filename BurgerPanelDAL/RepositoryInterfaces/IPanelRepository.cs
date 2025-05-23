using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    Task<int> GetAmountOfPanelsAsync();
    Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId);
    PanelClass ReadByName(string test);
    void AddNewPanelParticipant(PanelParticipant panelParticipant);
    IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId);
    IEnumerable<Recommendation> ReadRecommendations();
    void RemoveRecommendation(Guid recommendationId);
    PanelClass ReadPanelFromPanelLidByUser(UserClass? user);
    Enquete? ReadEnqueteFromPanelId(Guid panelId);
    Enquete? ReadEnqueteById(Guid enqueteId);
    void CreateEnquete(Enquete enquete);
    void UpdateEnquete(Enquete enquete);
    PanelClass ReadPanelFromEnquete(Guid enqueteEnqueteId);
    IEnumerable<Document> ReadAllDocumentsFromPanel(Guid panelId);
    IEnumerable<Document> ReadDocumentsFromPanel(Guid panelId);
    Document ReadProjectPaginaDocumentFromPanelId(Guid panelId);
    IEnumerable<Recommendation> ReadRecommendationsFromPanel(Guid panelId);
    void AddVote(Vote vote);
    IEnumerable<Vote> ReadVotesForRecommendation(Recommendation recommendation);
    Task<bool> UpdateRecommendation(Recommendation recommendation);
    void AddNewPanelRecommendation(Recommendation recommendation);
    PanelClass ReadPanelWithPhasesAndTasks(Guid panelId);
    IEnumerable<PhaseToDoItems> ReadToDoItemsFromPanelPhase(PanelPhase currentPhase);
    void ChangePanelPhase(PanelPhase currentPhase);
    void CreatePhaseToDoItem(PhaseToDoItems phasetoDoItem);
    IEnumerable<TimeLine>? ReadTimeLineFromPanelId(Guid panelId);
    void CreateTimeLine(TimeLine newTimeLine);
    Facilitation? GetFacilitationById(Guid bindingId);
    Document? GetDocumentById(Guid bindingId);
    PanelPhase? GetPanelPhaseById(Guid bindingId, Guid panelPanelId);
    IEnumerable<Phase> ReadAllPhases();
    void CreatePanelPhase(PanelPhase phaseToAdd);
    IEnumerable<PanelClass> ReadPanelsFromOrganizationWithPanelPhases(Guid organizationId);
    Task<PanelClass?> ReadPanelWithAllByIdAsync(Guid panelId);
}