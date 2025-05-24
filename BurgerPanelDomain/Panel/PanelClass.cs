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
    public PanelClass(Guid panelId, string topic, OrganizationClass? organization, List<PanelParticipant> participants,
        List<PanelPhase> phases, List<Recommendation> recommendations, PanelPhase currentPhase)
    {
        PanelId = panelId;
        Topic = topic;
        Organization = organization;
        Participants = participants;
        Phases = phases;
        Recommendations = recommendations;
        CurrentPhase = currentPhase;
    }

    public PanelClass(string topic, OrganizationClass organization)
    {
        PanelId = Guid.NewGuid();
        Topic = topic;
        Organization = organization;
        Recommendations = new List<Recommendation>();
        Participants = new List<PanelParticipant>();
        Phases = new List<PanelPhase>();
        CurrentPhase = Phases.FirstOrDefault();
    }

    public PanelClass(string topic, OrganizationClass organization, List<PanelParticipant> participants,
        List<PanelPhase> phases, List<Recommendation> recommendations)
    {
        Topic = topic;
        Organization = organization;
        Participants = participants;
        Phases = phases;
        Recommendations = recommendations;
        Phases = new List<PanelPhase>();
        CurrentPhase = Phases.FirstOrDefault();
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
    [Required] [Column(Order = 0)] public List<PanelPhase> Phases { get; set; }
    public List<Recommendation> Recommendations { get; set; }
    public IEnumerable<Facilitation>? Facilitations { get; set; }
    
    [Column(Order = 1)] public PanelPhase? CurrentPhase { get; private set; }
    public Enquete? Enquete { get; set; }

    [Required]
    [StringLength(255)]
    public string TenantId { get; set; }

    public PanelPhase GetCurrentPhase()
    {
        foreach (var panelPhase in Phases.OrderBy(p => p.Phase.PhaseType))
        {
            if(panelPhase.EndDate == null)
                return panelPhase;
        }
        return null;
    }
    public PanelPhase StartNextPhase()
    {
        var orderedPhases = Phases.OrderBy(p => p.Phase.PhaseType).ToList();
        
        for (int i = 0; i < orderedPhases.Count; i++)
        {
            if (orderedPhases[i].EndDate == null)
            {
                orderedPhases[i].EndDate = DateTime.UtcNow;
                orderedPhases[i+1].StartDate = DateTime.UtcNow;
                return orderedPhases[i];
            }
        }
        return null;
    }
}