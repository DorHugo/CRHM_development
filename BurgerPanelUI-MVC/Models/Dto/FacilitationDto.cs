using System.Text.Json.Serialization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models.Dto;

public class FacilitationDto
{
    public string OrganizationId { get; set; }

    public string PanelName { get; set; }

    public DateTime Date { get; set; }

    public int Duration { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Facilitation.MeetingType MeetingType { get; set; }
    
    public string? NameMeetingRoom { get; set; }
    
    public int? MeetingRoomCapacity { get; set; }
    
    public string? NameBuildingComplex { get; set; }
}