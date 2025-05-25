using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Organization;

namespace BurgerPanelDomain.Panel;

public class Facilitation : ITenanted
{
    [Key] [Required]
    public Guid FacilitationId { get; set; }
    [Required]
    public OrganizationClass Organization { get; set; }
    [Required]
    public Guid OrganizationId { get; set; }
    [Required]
    public PanelClass Panel { get; set; }
    [Required]
    public Guid PanelId { get; set; }
    [Required]
    public DateTime Date { get; set; }
    [Required]
    public int Duration { get; set; }
    [Required]
    public MeetingType Meeting { get; set; }
    [MaxLength(40)]

    public string? NameMeetingRoom { get; set; }

    public int? MeetingRoomCapacity { get; set; }
    [MaxLength(40)]

    public string? NameBuildingComplex { get; set; }

    public Facilitation(OrganizationClass organization, PanelClass panel, DateTime date,
        int duration, MeetingType meeting, string? nameMeetingRoom, int? meetingRoomCapacity, string? nameBuildingComplex)
    {
        FacilitationId = Guid.NewGuid();
        Organization = organization ?? throw new ArgumentNullException(nameof(organization));
        Panel = panel ?? throw new ArgumentNullException(nameof(panel));
        Date = date;
        Duration = duration;
        Meeting = meeting;
        NameMeetingRoom = nameMeetingRoom;
        MeetingRoomCapacity = meetingRoomCapacity;
        NameBuildingComplex = nameBuildingComplex;
    }

    public Facilitation(OrganizationClass organization, PanelClass panel, DateTime date,
        int duration, MeetingType meeting)
    {
        FacilitationId = Guid.NewGuid();
        Organization = organization ?? throw new ArgumentNullException(nameof(organization));
        Panel = panel ?? throw new ArgumentNullException(nameof(panel));
        Date = date;
        Duration = duration;
        Meeting = meeting;
    }

    public Facilitation()
    {
       
    }

    public enum MeetingType
    {
        Hybride,
        Fysiek,
        Online
    }

    public string TenantId { get; set; }
}