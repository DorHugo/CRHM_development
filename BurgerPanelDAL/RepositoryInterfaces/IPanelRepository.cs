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
}