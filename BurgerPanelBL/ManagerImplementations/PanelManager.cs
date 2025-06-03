using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BurgerPanelBL.ManagerImplementations;

public class PanelManager : BaseManager<PanelClass, IPanelRepository>, IPanelManager
{
    private readonly IEmailSender _emailSender;

    public PanelManager(IPanelRepository repository, IEmailSender emailSender) : base(repository)
    {
        _emailSender = emailSender;
    }

    /// <summary>
    ///     Saves ToDoItems of a panelPhase
    /// </summary>
    /// <param name="panelPhase"></param>
    public async Task SaveToDoItemChanges(PanelPhase panelPhase)
    {
        await Repository.SaveToDoItemChanges(panelPhase);
    }

    /// <summary>
    ///     returns the amount of panels
    /// </summary>
    /// <returns>The amount of panels</returns>
    public Task<int> GetAmountOfPanels()
    {
        return Repository.GetAmountOfPanelsAsync();
    }

    /// <summary>
    ///     Gets a panel with all its navigation properties by its id
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns></returns>
    public Task<PanelClass?> GetPanelWithAllById(Guid panelId)
    {
        return Repository.ReadPanelWithAllByIdAsync(panelId);
    }

    /// <summary>
    ///     returns the panel that has the topic
    /// </summary>
    /// <param name="test"></param>
    /// <returns>A panel (nullable)</returns>
    public Task<PanelClass?> GetPanelWithParticipantsByTopic(string test)
    {
        return Repository.ReadByTopicWithParticipantsAsync(test);
    }

    /// <summary>
    ///     Reads all the panels for a tenant
    /// </summary>
    /// <param name="tenantId"></param>
    /// <returns>An IENumerable of Panel</returns>
    public Task<IEnumerable<PanelClass>> GetPanelsForTenant(string tenantId)
    {
        return Repository.GetPanelsForTenantAsync(tenantId);
    }

    /// <summary>
    ///     Returns all recommendations
    /// </summary>
    /// <returns>An IEnumerable of Recommendation</returns>
    public Task<IEnumerable<Recommendation>> GetRecommendations()
    {
        return Repository.ReadRecommendationsAsync();
    }

    /// <summary>
    ///     Gets a recommendation with its panel
    /// </summary>
    /// <param name="recommendationId"></param>
    /// <returns>A recommendation (nullable)</returns>
    public Task<Recommendation?> GetRecommendationWithPanelById(Guid recommendationId)
    {
        return Repository.ReadRecommendationWithPanelByIdAsync(recommendationId);
    }

    /// <summary>
    ///     adds a user to a panel and returns the result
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
    ///     adds a new recommendation to a panel
    /// </summary>
    /// <param name="title"></param>
    /// <param name="description"></param>
    /// <param name="dueDate"></param>
    /// <param name="votes"></param>
    /// <param name="panel"></param>
    /// <param name="visibility"></param>
    /// <param name="isFinished"></param>
    /// <returns>the updated panel</returns>
    public async Task<PanelClass> AddRecommendationToPanelAsync(string title, string description, DateTime dueDate,
        List<Vote> votes, PanelClass panel, string visibility, bool isFinished)
    {
        var recommendation = new Recommendation(title, description, dueDate, votes, panel, panel.PanelId, visibility,
            isFinished);
        await Repository.CreateNewPanelRecommendationAsync(recommendation);
        panel.Recommendations.Add(recommendation);
        await Repository.UpdateAsync(panel);
        return panel;
    }

    /// <summary>
    ///     Returns the panels from an organization with their codes
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of panels</returns>
    public Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationIdWithCodes(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationIdAsync(organizationId);
    }

    /// <summary>
    ///     Creates a new enquete
    /// </summary>
    /// <param name="published"></param>
    /// <param name="questions"></param>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    /// <param name="panel"></param>
    /// <returns>The newly created enquete (nullable if creation failed)</returns>
    public async Task<Enquete?> AddEnqueteAsync(bool published, List<Question> questions, DateOnly startDate,
        DateOnly? endDate, PanelClass panel)
    {
        var enquete = new Enquete(published, questions, startDate, endDate);
        panel.Enquete = enquete;
        var succeeded = await Repository.CreateEnqueteAsync(enquete);
        if (!succeeded) return null;
        return enquete;
    }

    /// <summary>
    ///     Creates a new vote and adds it to the recommendation
    /// </summary>
    /// <param name="voted"></param>
    /// <param name="recommendationId"></param>
    /// <param name="userId"></param>
    /// <param name="comment"></param>
    /// <param name="recommendation"></param>
    /// <returns>The recommendation with the newly added vote</returns>
    public async Task<Recommendation> AddVoteToRecommendationAsync(VoteType voted, Guid recommendationId, Guid userId,
        string? comment, Recommendation recommendation)
    {
        var vote = new Vote(voted, recommendationId, userId, comment);
        await Repository.AddVote(vote);
        recommendation.Votes.Add(vote);
        await Repository.UpdateRecommendationAsync(recommendation);
        return recommendation;
    }

    /// <summary>
    ///     Gets a panel with its phases and tasks
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A panel (nullable)</returns>
    public Task<PanelClass?> GetPanelWithPhasesAndTasks(Guid panelId)
    {
        return Repository.ReadPanelWithPhasesAndTasksAsync(panelId);
    }

    /// <summary>
    ///     Gets the ToDoItems from a panelPhase
    /// </summary>
    /// <param name="currentPhase"></param>
    /// <returns>An IEnumerable of PhaseToDoItems</returns>
    public Task<IEnumerable<PhaseToDoItems>> GetToDoItemsFromPanelPhase(PanelPhase currentPhase)
    {
        return Repository.ReadToDoItemsFromPanelPhaseAsync(currentPhase);
    }

    /// <summary>
    ///     Updates a PanelPhase
    /// </summary>
    /// <param name="currentPhase"></param>
    public void ChangePanelPhase(PanelPhase currentPhase)
    {
        Repository.UpdatePanelPhaseAsync(currentPhase);
    }

    /// <summary>
    ///     Adds a phaseToDoItem
    /// </summary>
    /// <param name="todoItem"></param>
    /// <param name="currentPhase"></param>
    public async Task AddPhaseToDoItemAsync(ToDoItems todoItem, PanelPhase currentPhase)
    {
        var phasetoDoItem = new PhaseToDoItems
        {
            ToDoItems = todoItem,
            PanelPhase = currentPhase,
            IsFinished = false
        };
        await Repository.CreatePhaseToDoItem(phasetoDoItem);
    }

    /// <summary>
    ///     Gets the timeline from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of Timeline</returns>
    public Task<IEnumerable<TimeLine>> GetTimeLineFromPanelId(Guid panelId)
    {
        return Repository.ReadTimeLineFromPanelIdAsync(panelId);
    }

    /// <summary>
    ///     Creates a new Timeline for a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <param name="title"></param>
    /// <param name="context"></param>
    /// <param name="posttime"></param>
    /// <param name="bindingId"></param>
    /// <param name="bindingName"></param>
    public async Task AddTimeLine(Guid panelId, string title, string context, DateTime posttime, Guid? bindingId,
        string? bindingName)
    {
        PanelPhase? phase = null;
        Facilitation? facilitation = null;
        Document? document = null;
        var panel = GetByIdAsync(panelId).GetAwaiter().GetResult();
        if (bindingId != null)
            switch (bindingName)
            {
                case "Faciliteiten": facilitation = await Repository.GetFacilitationByIdAsync((Guid)bindingId); break;
                case "Verslag": document = await Repository.GetDocumentByIdAsync((Guid)bindingId); break;
                case "fasen":
                    phase = await Repository.GetPanelPhaseByIdAsync((Guid)bindingId, panel!.PanelId) ??
                            throw new InvalidOperationException(); break;
            }

        var newTimeLine = new TimeLine
        {
            Panel = panel ?? throw new InvalidOperationException(),
            Title = title,
            Contect = context,
            PosTime = posttime,
            PanelPhase = phase,
            Facilitation = facilitation,
            Document = document
        };
        await Repository.CreateTimeLineAsync(newTimeLine);
    }


    /// <summary>
    ///     Deletes a recommendation
    /// </summary>
    /// <param name="recommendationId"></param>
    public async Task RemoveRecommendationAsync(Guid recommendationId)
    {
        await Repository.DeleteRecommendationAsync(recommendationId);
    }

    /// <summary>
    ///     Creates a new panel
    /// </summary>
    /// <param name="topic"></param>
    /// <param name="objective"></param>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    /// <param name="org"></param>
    /// <returns>The newly created panel</returns>
    public async Task<PanelClass> AddPanelAsync(string topic, string objective, DateOnly startDate, DateOnly endDate,
        OrganizationClass org)
    {
        var panel = new PanelClass
        {
            Topic = topic,
            Objective = objective,
            StartDate = startDate,
            EndDate = endDate,
            Organization = org
        };

        return await Repository.CreateAsync(panel);
    }

    /// <summary>
    ///     Gets all phases
    /// </summary>
    /// <returns>An IEnumerable of Phase</returns>
    public Task<IEnumerable<Phase>> GetAllPhases()
    {
        return Repository.ReadAllPhasesAsync();
    }

    /// <summary>
    ///     Adds a new PanelPhase
    /// </summary>
    /// <param name="phase"></param>
    /// <param name="panel"></param>
    public void AddPanelPhase(Phase phase, PanelClass panel)
    {
        var phaseToAdd = new PanelPhase
        {
            Panel = panel,
            Phase = phase
        };
        if (phase.PhaseType == PhaseType.Rekrutering)
            phaseToAdd.StartDate = DateTime.UtcNow;

        Repository.CreatePanelPhaseAsync(phaseToAdd);
    }

    /// <summary>
    ///     Gets all panels from an organization with its panelPhases
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns></returns>
    public Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationWithPanelPhases(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationWithPanelPhases(organizationId);
    }

    /// <summary>
    ///     Gets a panel with all its navigation properties by id
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A Panel (nullable)</returns>
    public Task<PanelClass?> GetPanelWithAllByIdAsync(Guid panelId)
    {
        return Repository.ReadPanelWithAllByIdAsync(panelId);
    }

    /// <summary>
    ///     Gets the panel for the project page
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A Panel (nullable)</returns>
    public Task<PanelClass?> GetPanelForProjectPagina(Guid panelId)
    {
        return Repository.ReadPanelForProjectPagina(panelId);
    }

    /// <summary>
    ///     Gets the first 15 panels with their organizations and phases
    /// </summary>
    /// <returns></returns>
    public Task<IEnumerable<PanelClass>> GetFirs15PanelsWithOrganizationAndPhases()
    {
        return Repository.ReadFirst10PanelsWithOrganizationAndPanelPhasesAsync();
    }

    public IEnumerable<PanelParticipant> GetPanelParticipantsFromPanelId(Guid panelId)
    {
        return Repository.ReadPanelParticipantsFromPanelId(panelId);
    }

    public void DeleteTimeLine(Guid timelineid)
    {
        Repository.RemoveTimeLine(timelineid);
    }

    public void DeleteAnnouncement(Guid announcementId)
    {
        Repository.RemoveAnnouncement(announcementId);
    }


    /// <summary>
    ///     gets the panel from a user that is also a panellid
    /// </summary>
    /// <param name="user"></param>
    /// <returns>A panel</returns>
    public Task<PanelClass?> GetPanelFromPanelLidByUser(UserClass? user)
    {
        return Repository.ReadPanelFromPanelLidByUserAsync(user);
    }

    /// <summary>
    ///     Updates a recommendation
    /// </summary>
    /// <param name="recommendation"></param>
    public async Task UpdateRecommendation(Recommendation recommendation)
    {
        await Repository.UpdateRecommendationAsync(recommendation);
    }

    /// <summary>
    ///     Gets the enquete from a panelId
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An enquete (nullable)</returns>
    public Enquete? GetEnqueteFromPanelId(Guid panelId)
    {
        return Repository.ReadEnqueteFromPanelId(panelId);
    }

    /// <summary>
    ///     Gets the enquete by its id
    /// </summary>
    /// <param name="enqueteId"></param>
    /// <returns>An enquete (nullable)</returns>
    public Task<Enquete?> GetEnqueteById(Guid enqueteId)
    {
        return Repository.ReadEnqueteByIdAsync(enqueteId);
    }

    /// <summary>
    ///     Gets the votes for a recommendation
    /// </summary>
    /// <param name="recommendation"></param>
    /// <returns>An IEnumerable of vote</returns>
    public Task<IEnumerable<Vote>> GetVotesForRecommendation(Recommendation recommendation)
    {
        return Repository.ReadVotesForRecommendationAsync(recommendation);
    }

    /// <summary>
    ///     Adds an enquete (seeds with default if null) too panel and fetches the entire panel from the database
    /// </summary>
    /// <param name="panelId"></param>
    /// <param name="published"></param>
    /// <param name="questions"></param>
    /// <param name="startDate"></param>
    /// <param name="endDate"></param>
    public async Task<PanelClass?> GetPanelWithAllAndEnquete(Guid panelId, bool published, List<Question> questions,
        DateOnly startDate, DateOnly? endDate)
    {
        var panel = await GetPanelWithAllById(panelId);

        if (panel is null) return null;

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
    ///     Updates an enquete
    /// </summary>
    /// <param name="enquete"></param>
    public void ChangeEnquete(Enquete enquete)
    {
        Repository.UpdateEnqueteAsync(enquete);
    }

    /// <summary>
    ///     Gets the panel from an enquete
    /// </summary>
    /// <param name="enqueteEnqueteId"></param>
    /// <returns>A panel (nullable)</returns>
    public Task<PanelClass?> GetPanelFromEnquete(Guid enqueteEnqueteId)
    {
        return Repository.ReadPanelFromEnqueteAsync(enqueteEnqueteId);
    }

    /// <summary>
    ///     Sends a mail too participants
    /// </summary>
    /// <param name="panel"></param>
    /// <param name="subject"></param>
    /// <param name="body"></param>
    public async void SendMailsTooPanelParticipantsAsync(PanelClass panel, string subject, string body)
    {
        foreach (var person in panel.Participants)
        {
            body = body.Replace("[Naam]", person.User.UserName);
            await _emailSender.SendEmailAsync(person.User.Email ?? throw new InvalidOperationException(), subject,
                body);
        }
    }

    /// <summary>
    ///     Gets the documents from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of document</returns>
    public Task<IEnumerable<Document>> GetDocumentsFromPanel(Guid panelId)
    {
        return Repository.ReadDocumentsFromPanelAsync(panelId);
    }

    /// <summary>
    ///     Gets the projectpagina document from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A document (nullable)</returns>
    public Task<Document?> GetProjectPaginaDocumentFromPanelId(Guid panelId)
    {
        return Repository.ReadProjectPaginaDocumentFromPanelIdAsync(panelId);
    }

    /// <summary>
    ///     returns the recommendations from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>An IEnumerable of recommendation</returns>
    public Task<IEnumerable<Recommendation>> GetRecommendationsForPanel(Guid panelId)
    {
        return Repository.ReadRecommendationsFromPanelAsync(panelId);
    }

    /// <summary>
    ///     returns the panels from an organization
    /// </summary>
    /// <param name="organizationId"></param>
    /// <returns>An IEnumerable of panel</returns>
    public Task<IEnumerable<PanelClass>> GetPanelsFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationIdAsync(organizationId);
    }
}