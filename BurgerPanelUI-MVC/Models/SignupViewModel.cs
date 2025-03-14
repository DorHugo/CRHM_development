using System.ComponentModel.DataAnnotations;
using BurgerPanelUI_MVC.Models.CustomConstraints;

namespace BurgerPanelUI_MVC.Models;

public class SignupViewModel
{
    public SignupViewModel()
    {
        Voornaam = string.Empty;
        Achternaam = string.Empty;
        Email = string.Empty;
        Gender = string.Empty;
        City = string.Empty;
        BirthDate = DateTime.MinValue;
    }

    public bool WantsToSignup { get; set; }

    [Required(ErrorMessage = "Voornaam is verplicht")]
    public string Voornaam { get; set; }

    [Required(ErrorMessage = "Achternaam is verplicht")]
    public string Achternaam { get; set; }

    [Required(ErrorMessage = "E-mail is verplicht")]
    [EmailAddress(ErrorMessage = "Ongeldig e-mailadres")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Geboortedatum is verplicht")]
    [CustomDate]
    public DateTime BirthDate { get; set; }

    [Required(ErrorMessage = "Geslacht is verplicht")]
    public string Gender { get; set; }

    [Required(ErrorMessage = "Gemeente is verplicht")]
    public string City { get; set; }
}