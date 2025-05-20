using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.ContentManagement;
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

    public Task<int> GetAmountOfPanels()
    {
        return Repository.GetAmountOfPanelsAsync();
    }

    public PanelClass GetByName(string test)
    {
        return Repository.ReadByName(test);
    }

    public Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId)
    {
        return Repository.GetPanelsForTenantAsync(tenantId);
    }

    public IEnumerable<Recommendation> GetRecommendations()
    {
        return Repository.ReadRecommendations();
    }

    public PanelClass AddUserToPanel(PanelParticipant panelParticipant, PanelClass panelPanel)
    {
        Repository.AddNewPanelParticipant(panelParticipant);
        panelPanel.Participants.Add(panelParticipant);
        Repository.UpdateAsync(panelPanel);
        return panelPanel;
        panelPanel.Participants.Add(panelParticipant);
        Repository.UpdateAsync(panelPanel);
        return panelPanel;
    }

    public PanelClass AddRecommendationToPanel(Recommendation recommendation, PanelClass panelPanel)
    {
        Repository.AddNewPanelRecommendation(recommendation);
        panelPanel.Recommendations.Add(recommendation);
        Repository.UpdateAsync(panelPanel);
        return panelPanel;
    }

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
        return Repository.ReadPanelsFromOrganizationId(organizationId);
    }
    public void DeleteRecommendation(Guid recommendationId)
    {
        Repository.RemoveRecommendation(recommendationId);
    }

    public void UpdateRecommendation(Recommendation recommendation)
    {
        Repository.UpdateRecommendation(recommendation);
    }

    public IEnumerable<PanelClass> GetPanelsFromOrganizationId(Guid organizationId)
    {
        return Repository.ReadPanelsFromOrganizationId(organizationId);
    }
    
    public PanelClass GetPanelFromPanelLidByUser(UserClass? user)
    {
        return Repository.ReadPanelFromPanelLidByUser(user);
    }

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
        return Repository.ReadEnqueteFromPanelId(PanelId);
    }

    public Enquete? GetEnqueteById(Guid enqueteId)
    {
        return Repository.ReadEnqueteById(enqueteId);
    }

    public void AddEnquete(Enquete enquete)
    {
        Repository.CreateEnquete(enquete);
    }

    public void ChangeEnquete(Enquete enquete)
    {
        Repository.UpdateEnquete(enquete);
    }

    public PanelClass GetPanelFromEnquete(Guid enqueteEnqueteId)
    {
        return Repository.ReadPanelFromEnquete(enqueteEnqueteId);
    }

    public async void SendMailsTooPanelParticipants(PanelClass panel, string subject, string body)
    {
        foreach (var person in panel.Participants)
        {
            body = body.Replace("[Naam]",person.User.UserName);
            await _emailSender.SendEmailAsync(person.User.Email, subject, body);
        }

    }
    
    public Task<int> GetAmountOfPanels()
    {
        return Repository.GetAmountOfPanelsAsync();
    }

    public IEnumerable<Document> GetDocumentsFromPanel(Guid PanelId)
    {
        return Repository.ReadDocumentsFromPanel(PanelId);
    }

    public Document GetProjectPaginaDocumentFromPanelId(Guid PanelId)
    {
        return Repository.ReadProjectPaginaDocumentFromPanelId(PanelId);
    }

    public IEnumerable<Recommendation> GetRecommendationsForPanel(Guid PanelId)
    {
        return Repository.ReadRecommendationsFromPanel(PanelId);
    }
}
