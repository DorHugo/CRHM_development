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
    void AddNewPanelParticipant(PanelParticipant panelParticipant);
    void AddNewPanelRecommendation(Recommendation recommendation);

}