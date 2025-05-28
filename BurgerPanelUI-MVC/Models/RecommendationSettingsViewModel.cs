using System.ComponentModel.DataAnnotations;

namespace BurgerPanelUI_MVC.Models;

public class RecommendationSettingsViewModel
{
    public Guid RecommendationId { get; set; }
    public Guid? PanelId { get; set; }


    [Required] public string Visibility { get; set; }

    [Required] [DataType(DataType.Date)] public DateTime DueDate { get; set; }
}