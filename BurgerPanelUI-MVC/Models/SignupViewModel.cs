using System.ComponentModel.DataAnnotations;
using CA.Validation;

namespace BurgerPanelUI_MVC.Models;

public class SignupViewModel
{
    public bool WantsToSignup { get; set; }

    public string Voornaam { get; set; }
    public string Achternaam { get; set; }

    [EmailAddress] public string Email { get; set; }

    [CustomDate] public DateOnly BirthDate { get; set; }

    public string Gender { get; set; }

    public string City { get; set; }
}