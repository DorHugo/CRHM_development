using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    Task<PanelClass?> ReadPanelWithAllByIdAsync(Guid panelId);
    Task<int> GetAmountOfPanelsAsync();
    Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId);
    Task<PanelClass?> ReadByTopicWithParticipantsAsync(string topic);
    Task<bool> CreateNewPanelParticipantAsync(PanelParticipant panelParticipant);
    Task<IEnumerable<PanelClass>> ReadPanelsFromOrganizationIdAsync(Guid organizationId);
    Task<IEnumerable<Recommendation>> ReadRecommendationsAsync();
    Task<Recommendation?> ReadRecommendationWithPanelByIdAsync(Guid recommendationId);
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
    Task<bool> AddVote(Vote vote);
    Task<IEnumerable<Vote>> ReadVotesForRecommendationAsync(Recommendation recommendation);
    Task<bool> UpdateRecommendationAsync(Recommendation recommendation);
    Task<PanelClass?> ReadPanelWithPhasesAndTasksAsync(Guid panelId);
    Task<IEnumerable<PhaseToDoItems>> ReadToDoItemsFromPanelPhaseAsync(PanelPhase currentPhase);
    Task<bool> UpdatePanelPhaseAsync(PanelPhase currentPhase);
    Task<bool> CreatePhaseToDoItem(PhaseToDoItems phasetoDoItem);
    Task<IEnumerable<TimeLine>> ReadTimeLineFromPanelIdAsync(Guid panelId);
    Task<bool> CreateTimeLineAsync(TimeLine newTimeLine);
    Task<Facilitation?> GetFacilitationByIdAsync(Guid bindingId);
    Task<Document?> GetDocumentByIdAsync(Guid bindingId);
    Task<PanelPhase?> GetPanelPhaseByIdAsync(Guid bindingId, Guid panelId);
    Task<IEnumerable<Phase>> ReadAllPhasesAsync();
    Task<bool> CreatePanelPhaseAsync(PanelPhase phaseToAdd);
    Task<IEnumerable<PanelClass>> ReadPanelsFromOrganizationWithPanelPhases(Guid organizationId);
    Task SaveToDoItemChanges(PanelPhase panelPhase);
    Task<PanelClass?> ReadPanelForProjectPagina(Guid panelId);
    Task<IEnumerable<PanelClass>> ReadFirst10PanelsWithOrganizationAndPanelPhasesAsync();
    IEnumerable<PanelParticipant> ReadPanelParticipantsFromPanelId(Guid panelId);
    void RemoveTimeLine(Guid timelineid);
    void RemoveAnnouncement(Guid announcementId);
}