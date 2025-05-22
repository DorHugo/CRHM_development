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
    Task<Recommendation?> ReadRecommendationWithPanelById(Guid recommendationId);
    Task<bool> DeleteRecommendationAsync(Guid recommendationId);
    Task<PanelClass> ReadPanelFromPanelLidByUserAsync(UserClass? user);
    Enquete? ReadEnqueteFromPanelId(Guid panelId);
    Task<Enquete?> ReadEnqueteByIdAsync(Guid enqueteId);
    Task<bool> CreateEnqueteAsync(Enquete enquete);
    Task<bool> UpdateEnqueteAsync(Enquete enquete);
    Task<PanelClass?> ReadPanelFromEnqueteAsync(Guid enqueteId);
    IEnumerable<Document> ReadAllDocumentsFromPanel(Guid panelId);
    Task<IEnumerable<Document>> ReadDocumentsFromPanelAsync(Guid panelId);
    Task<Document?> ReadProjectPaginaDocumentFromPanelIdAsync(Guid panelId);
    Task<IEnumerable<Recommendation>> ReadRecommendationsFromPanelAsync(Guid PanelId);
    Task<bool> CreateNewPanelRecommendationAsync(Recommendation recommendation);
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
}