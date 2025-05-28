using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models.Dto;

public class VoteDto
{
    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VoteType Voted { get; set; }

    public string? Comment { get; set; }
    public Recommendation Recommendation { get; set; }
}