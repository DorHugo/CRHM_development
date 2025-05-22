using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BurgerPanelBL.ManagerImplementations;

public class PanelManager : BaseManager<PanelClass, IPanelRepository>, IPanelManager
{
    /// <summary>
    /// returns the amount of panels
    /// </summary>
    /// <returns>The amount of panels</returns>
    public Task<int> GetAmountOfPanels()
    {
        return Repository.GetAmountOfPanelsAsync();
    }

    public Task<PanelClass?> GetPanelWithAllById(Guid panelId)
    private readonly IEmailSender _emailSender;
    public PanelManager(IPanelRepository repository, IEmailSender emailSender) : base(repository)
    {
        _emailSender = emailSender;
    }
    
    public PanelClass GetByName(string test)
    {
        return Repository.ReadPanelWithAllByIdAsync(panelId);
    }

    /// <summary>
    /// returns the panel that has the topic
    /// </summary>
    /// <param name="test"></param>
    /// <returns></returns>
    public Task<PanelClass?> GetPanelWithParticipantsByTopic(string test)
    {
        return Repository.ReadByTopicWithParticipantsAsync(test);
    }

    /// <summary>
    /// Reads all the panels for a tenant
    /// </summary>
    /// <param name="tenantId"></param>
    /// <returns>An IENumerable of Panel</returns>
    public Task<IEnumerable<PanelClass>> GetPanelsForTenant(string tenantId)
    {
        return Repository.GetPanelsForTenantAsync(tenantId);
    }

    /// <summary>
    /// Returns all recommendations
    /// </summary>
    /// <returns>An IEnumerable of Recommendation</returns>
    public Task<IEnumerable<Recommendation>> GetRecommendations()
    {
        return Repository.ReadRecommendationsAsync();
    }

    public Task<Recommendation?> GetRecommendationWithPanelById(Guid recommendationId)
    {
        return Repository.ReadRecommendationWithPanelById(recommendationId);
    }

    /// <summary>
    /// adds a user to a panel and returns the result
    /// </summary>
    /// <param name="isAnonymous"></param>
    /// <param name="user"></param>
    /// <param name="panel"></param>
    /// <returns>The updated panel</returns>
    public async Task<PanelClass> AddUserToPanelAsync(bool isAnonymous, UserClass user, PanelClass panel)
    {
        var panelParticipant = new PanelParticipant(isAnonymous, user, panel);
        await Repository.CreateNewPanelParticipantAsync(panelParticipant);
        panel.Participants.Add(panelParticipant);
        await Repository.UpdateAsync(panel);
        return panel;
    }

    /// <summary>
    /// adds a new recommendation too a panel
    /// </summary>
    /// <param name="title"></param>
    /// <param name="description"></param>
    /// <param name="dueDate"></param>
    /// <param name="votes"></param>
    /// <param name="panel"></param>
    /// <returns>the updated panel</returns>
    public async Task<PanelClass> AddRecommendationToPanelAsync(string title, string description, DateTime dueDate,
        IEnumerable<Vote> votes, PanelClass panel)
    {
        var recommendation = new Recommendation(title, description, dueDate, votes, panel, panel.PanelId);
        await Repository.CreateNewPanelRecommendationAsync(recommendation);
        panel.Recommendations.Add(recommendation);
        await Repository.UpdateAsync(panel);
        return panel;
    }

    /// <summary>
    /// Returns the panels from an organization with their codes
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of panels</returns>
    public Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationIdWithCodes(Guid organizationId)
    public Recommendation AddVoteToRecommendation(Vote vote, Recommendation recommendation)
    {
        Repository.AddVote(vote);
        recommendation.Votes.Add(vote);
        Repository.UpdateRecommendation(recommendation);
        return recommendation;
    }
    
    public PanelClass GetPanelWithPhasesAndTasks(Guid panelId)
    {
        return Repository.ReadPanelWithPhasesAndTasks(panelId);
    }

    public IEnumerable<PhaseToDoItems> GetToDoItemsFromPanelPhase(PanelPhase currentPhase)
    {
        return Repository.ReadToDoItemsFromPanelPhase(currentPhase);
    }

    public void ChangePanelPhase(PanelPhase currentPhase)
    {
         Repository.ChangePanelPhase(currentPhase);
    }

    public void AddPhaseToDoItem(ToDoItems todoItem, PanelPhase currentPhase)
    {
        var phasetoDoItem = new PhaseToDoItems
        {
            ToDoItems = todoItem,
            PanelPhase = currentPhase,
            IsFinished = false
        };
        Repository.CreatePhaseToDoItem(phasetoDoItem);
    }

    public IEnumerable<TimeLine>? GetTimeLineFromPanelId(Guid panelId)
    {
        return Repository.ReadTimeLineFromPanelId(panelId);
    }

    public void AddTimeLine(Guid panelId)
    {
        var panel = GetByIdAsync(panelId).GetAwaiter().GetResult();
        var newTimeLine = new TimeLine
        {
            Panel = panel,
        };
        Repository.CreateTimeLine(newTimeLine);
    }


    public IEnumerable<PanelClass> GetPanelsFromOrganizationIdWithCodes(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationIdAsync(organizationId);
    }

    /// <summary>
    /// Deletes a recommendation
    /// </summary>
    /// <param name="recommendationId"></param>
    public async Task RemoveRecommendationAsync(Guid recommendationId)
    {
        await Repository.DeleteRecommendationAsync(recommendationId);
    }

    /// <summary>
    /// gets the panel from a user that is also a panellid
    /// </summary>
    /// <param name="user"></param>
    /// <returns>A panel</returns>
    public Task<PanelClass> GetPanelFromPanelLidByUser(UserClass? user)
    public void UpdateRecommendation(Recommendation recommendation)
    {
        Repository.UpdateRecommendation(recommendation);
    }

    public IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadPanelFromPanelLidByUserAsync(user);
    }

    /// <summary>
    /// Gets the enquete from a panelId
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An enquete (nullable)</returns>
    public Enquete? GetEnqueteFromPanelId(Guid panelId)
    {
        return Repository.ReadEnqueteFromPanelId(panelId);
    }

    /// <summary>
    /// Gets the enquete by its id
    /// </summary>
    /// <param name="enqueteId"></param>
    /// <returns>An enquete (nullable)</returns>
    public Task<Enquete?> GetEnqueteById(Guid enqueteId)
    public Document GetProjectPaginaDocumentFromPanelId(Guid PanelId)
    {
        return Repository.ReadProjectPaginaDocumentFromPanelId(PanelId);
    }

    public IEnumerable<Recommendation> GetRecommendationsForPanel(Guid PanelId)
    {
       return Repository.ReadRecommendationsFromPanel(PanelId);
    }

    public IEnumerable<Vote> GetVotesForRecommendation(Recommendation recommendation)
    {
        return Repository.ReadVotesForRecommendation(recommendation);
    }
    public Enquete? GetEnqueteFromPanelId(Guid PanelId)
    {
        return Repository.ReadEnqueteByIdAsync(enqueteId);
    }

    /// <summary>
    /// Adds an enquete (seeds with default if null) too panel and fetches the entire panel from the database
    /// </summary>
    /// <param name="published"></param>
    /// <param name="questions"></param>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    public async Task<PanelClass?> GetPanelWithAllAndEnquete(Guid panelId, bool published, List<Question> questions, DateOnly startDate, DateOnly? endDate)
    {
        var panel = await GetPanelWithAllById(panelId);

        if (panel is null)
        {
            return null;
        }
        
        if (panel.Enquete is null)
        {
            var enquete = new Enquete(published, questions, startDate, endDate);
            await Repository.CreateEnqueteAsync(enquete);
            panel.Enquete = enquete;
            await ChangeAsync(panel);
        }

        return panel;
    }

    /// <summary>
    /// Updates an enquete
    /// </summary>
    /// <param name="enquete"></param>
    public void ChangeEnquete(Enquete enquete)
    {
        Repository.UpdateEnqueteAsync(enquete);
    }

    /// <summary>
    /// Gets the panel from an enquete
    /// </summary>
    /// <param name="enqueteEnqueteId"></param>
    /// <returns>A panel (nullable)</returns>
    public Task<PanelClass?> GetPanelFromEnquete(Guid enqueteEnqueteId)
    {
        return Repository.ReadPanelFromEnqueteAsync(enqueteEnqueteId);
    }

    /// <summary>
    /// Sends a mail too participants
    /// </summary>
    /// <param name="panel"></param>
    /// <param name="subject"></param>
    /// <param name="body"></param>
    public async void SendMailsTooPanelParticipantsAsync(PanelClass panel, string subject, string body)
    {
        foreach (var person in panel.Participants)
        {
            body = body.Replace("[Naam]", person.User.UserName);
            await emailSender.SendEmailAsync(person.User.Email, subject, body);
        }

    }
    
    public Task<int> GetAmountOfPanels()
    {
        return Repository.GetAmountOfPanelsAsync();
    }

    /// <summary>
    /// Gets the documents from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of document</returns>
    public Task<IEnumerable<Document>> GetDocumentsFromPanel(Guid panelId)
    {
        return Repository.ReadDocumentsFromPanelAsync(panelId);
    }

    /// <summary>
    /// Gets the projectpagina document from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A document (nullable)</returns>
    public Task<Document?> GetProjectPaginaDocumentFromPanelId(Guid panelId)
    {
        return Repository.ReadProjectPaginaDocumentFromPanelIdAsync(panelId);
    }

    /// <summary>
    /// returns the recommendations from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of recommendation</returns>
    public Task<IEnumerable<Recommendation>> GetRecommendationsForPanel(Guid panelId)
    {
        return Repository.ReadRecommendationsFromPanelAsync(panelId);
    }

    /// <summary>
    /// returns the panels from an organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of panel</returns>
    public Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationIdAsync(organizationId);
    }
}
