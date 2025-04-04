using BurgerPanelDomain.Organization;

namespace BurgerPanelDomain.Panel;

public class Facilitation
{
    public Guid FacilitationId { get; set; }
    
    public OrganizationClass Organization { get; set; }
    
    public PanelClass Panel { get; set; }
    
    public DateTime Date { get; set; }
    
    public TimeOnly Duration { get; set; }

    public Facilitation(Guid facilitationId, OrganizationClass organization, PanelClass panel, DateTime date,
        TimeOnly duration)
    {
        FacilitationId = facilitationId;
        Organization = organization ?? throw new ArgumentNullException(nameof(organization));
        Panel = panel ?? throw new ArgumentNullException(nameof(panel));
        Date = date;
        Duration = duration;
    }
    
}