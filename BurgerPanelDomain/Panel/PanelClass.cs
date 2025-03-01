using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Organization;

namespace BurgerPanelDomain.Panel;

public class PanelClass
{
    public PanelClass(Guid id, string topic, OrganizationClass organization, List<PanelParticipant> participants,
        List<Phase> phases, List<Recommendation> recommendations, Phase currentPhase)
    {
        Id = id;
        Topic = topic;
        Organization = organization;
        Participants = participants;
        Phases = phases;
        Recommendations = recommendations;
        CurrentPhase = currentPhase;
    }

    public PanelClass(string topic, OrganizationClass organization, List<Phase> phases)
    {
        Id = Guid.NewGuid();
        Topic = topic;
        Organization = organization;
        Phases = phases;
        Recommendations = new List<Recommendation>();
        Participants = new List<PanelParticipant>();
        CurrentPhase = Phases.First();
    }

    public PanelClass(string topic, OrganizationClass organization, List<PanelParticipant> participants,
        List<Phase> phases, List<Recommendation> recommendations)
    {
        Topic = topic;
        Organization = organization;
        Participants = participants;
        Phases = phases;
        Recommendations = recommendations;
        CurrentPhase = Phases.First();
    }

    public PanelClass()
    {
    }

    [Key] [Required] public Guid Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the topic of the panel")]
    public string Topic { get; set; }

    [Required] public OrganizationClass Organization { get; set; }
    [Required] public List<PanelParticipant> Participants { get; set; }
    [Required] public List<Phase> Phases { get; set; }
    public List<Recommendation> Recommendations { get; set; }
    public Phase CurrentPhase { get; private set; }

    public void NextPhase()
    {
        CurrentPhase = Phases.ElementAt(Phases.IndexOf(CurrentPhase) + 1);
    }
}