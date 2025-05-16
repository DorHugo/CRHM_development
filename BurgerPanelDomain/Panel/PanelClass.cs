using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDomain.Panel;

public class PanelClass : ITenanted
{
    public PanelClass(Guid panelId, string topic, OrganizationClass organization, List<PanelParticipant> participants,
        List<Phase> phases, List<Recommendation> recommendations, Phase currentPhase)
    {
        PanelId = panelId;
        Topic = topic;
        Organization = organization;
        Participants = participants;
        Phases = phases;
        Recommendations = recommendations;
        CurrentPhase = currentPhase;
    }

    public PanelClass(string topic, OrganizationClass organization, List<Phase> phases)
    {
        PanelId = Guid.NewGuid();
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

    [Key] [Required] public Guid PanelId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the topic of the panel")]
    [StringLength(255)]
    public string Topic { get; set; }

    [Required] public OrganizationClass Organization { get; set; }
    [Required] public List<PanelParticipant> Participants { get; set; }
    [Required] [Column(Order = 0)] public List<Phase> Phases { get; set; }
    public List<Recommendation> Recommendations { get; set; }
    public IEnumerable<Facilitation>? Facilitations { get; set; }
    [Column(Order = 1)] public Phase? CurrentPhase { get; private set; }
    public Enquete? Enquete { get; set; }

    public void NextPhase()
    {
        if (CurrentPhase != null) CurrentPhase = Phases.ElementAt(Phases.IndexOf(CurrentPhase) + 1);
    }

    [Required]
    [StringLength(255)]
    public string TenantId { get; set; }
}