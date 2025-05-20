using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.User;

namespace BurgerPanelUI_MVC.Models;

public class UserManagementViewModel
{
    public IEnumerable<UserClass> Users { get; set; }
    public NewUserModel NewUserModel { get; set; }
}

public class NewUserModel
{
    [Required]
    [Display(Name = "First Name")]
    public string FirstName { get; set; }

    [Required]
    [Display(Name = "Last Name")]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public string ConfirmPassword { get; set; }
}
