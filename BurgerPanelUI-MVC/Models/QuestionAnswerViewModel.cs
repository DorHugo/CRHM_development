using System.ComponentModel.DataAnnotations;

namespace BurgerPanelUI_MVC.Models;

public class QuestionAnswerViewModel
{
    [Required]
    public Guid QuestionId { get; set; }
        
    [Required(ErrorMessage = "Een antwoord is verplicht")]
    public Guid SelectedOptionId { get; set; }
}