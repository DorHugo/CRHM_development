using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    Task<int> GetAmountOfPanelsAsync();
    Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId);
    Task<PanelClass?> ReadByTopicWithParticipantsAsync(string topic);
    Task<bool> CreateNewPanelParticipantAsync(PanelParticipant panelParticipant);
    Task<IEnumerable<PanelClass>> ReadPanelsFromOrganizationIdAsync(Guid organizationId);
    Task<IEnumerable<Recommendation>> ReadRecommendationsAsync();
    Task<Recommendation?> ReadRecommendationWithPanelById(Guid recommendationId);
    Task<bool> DeleteRecommendationAsync(Guid recommendationId);
    Task<PanelClass?> ReadPanelFromPanelLidByUserAsync(UserClass? user);
    Enquete? ReadEnqueteFromPanelId(Guid panelId);
    Task<Enquete?> ReadEnqueteByIdAsync(Guid enqueteId);
    Task<bool> CreateEnqueteAsync(Enquete enquete);
    Task<bool> UpdateEnqueteAsync(Enquete enquete);
    Task<PanelClass?> ReadPanelFromEnqueteAsync(Guid enqueteId);
    Task<IEnumerable<Document>> ReadAllDocumentsFromPanelAsync(Guid panelId);
    Task<IEnumerable<Document>> ReadDocumentsFromPanelAsync(Guid panelId);
    Task<Document?> ReadProjectPaginaDocumentFromPanelIdAsync(Guid panelId);
    Task<IEnumerable<Recommendation>> ReadRecommendationsFromPanelAsync(Guid panelId);
    Task<bool> CreateNewPanelRecommendationAsync(Recommendation recommendation);
    void AddVote(Vote vote);
    IEnumerable<Vote> ReadVotesForRecommendation(Recommendation recommendation);
    Task<bool> UpdateRecommendation(Recommendation recommendation);
    Task<PanelClass?> ReadPanelWithPhasesAndTasksAsync(Guid panelId);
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
    Task SaveToDoItemChanges(PanelPhase panelPhase);
    Task<PanelClass?> ReadPanelForProjectPagina(Guid panelId);
    IEnumerable<PanelClass> ReadFirst10PanelsFromOrganizationWithPanelPhases();
}