using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IPanelManager : IManager<PanelClass>
{
    Task<int> GetAmountOfPanels();
    Task<PanelClass?> GetPanelByTopic(string test);
    Task<IEnumerable<PanelClass>> GetPanelsForTenant(string tenantId);
    Task<PanelClass> AddUserToPanelAsync(bool isAnonymous, UserClass user, PanelClass panel);
    Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationIdWithCodes(Guid organizationId);
    Task<PanelClass> GetPanelFromPanelLidByUser(UserClass? user);
    Enquete? GetEnqueteFromPanelId(Guid panelId);
    Task<Enquete?> GetEnqueteById(Guid enqueteId);
    Task AddEnquete(bool published, List<Question> questions, DateOnly startDate, DateOnly? endDate);
    void ChangeEnquete(Enquete enquete);
    Task<PanelClass?> GetPanelFromEnquete(Guid enqueteEnqueteId);
    void SendMailsTooPanelParticipantsAsync(PanelClass panel, string subject, string body);

    Task<IEnumerable<Document>> GetDocumentsFromPanel(Guid PanelId);
    Task<IEnumerable<Recommendation>> GetRecommendations();
    Task<Document?> GetProjectPaginaDocumentFromPanelId(Guid PanelId);
    Task RemoveRecommendationAsync(Guid recommendationId);
    Task<IEnumerable<Recommendation>> GetRecommendationsForPanel(Guid PanelId);

    Task<PanelClass> AddRecommendationToPanelAsync(string title, string description, DateTime dueDate,
        IEnumerable<Vote> votes, PanelClass panel);

}