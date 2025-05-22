using Microsoft.Build.Framework;

namespace BurgerPanelUI_MVC.Models.Dto;

public class RecommendationDto
{
    [Required]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public DateTime DueDate { get; set; }
    
    [Required]
    public string Visibility { get; set; }

    [Required]
    public string PanelName { get; set; }
    [Required]
    public string PanelId { get; set; }
}