using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models.CustomConstraints;

namespace BurgerPanelUI_MVC.Models;

public class SignupViewModel
{
    public bool WantsToSignup { get; set; }

    [Required(ErrorMessage = "Voornaam is verplicht")]
    public string? Voornaam { get; set; }

    [Required(ErrorMessage = "Achternaam is verplicht")]
    public string? Achternaam { get; set; }

    [Required(ErrorMessage = "E-mail is verplicht")]
    [EmailAddress(ErrorMessage = "Ongeldig e-mailadres")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Geboortedatum is verplicht")]
    public string BirthDate { get; set; }

    public List<ExtraQuestionAnswerDto>? ExtraQuestionsAntwoorden { get; set; } = new();
    
    public string? PanelTopic { get; set; }
    public string? Gemeente { get; set; }
    public string? RecruitmentId { get; set; }
    public string? Geslacht { get; set; }
    public string? Code { get; set; }
    public QuestionGroup? ExtraQuestions { get; set; }
}

public class ExtraQuestionAnswerDto
{
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }
}