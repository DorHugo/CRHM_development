using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;

namespace BurgerPanelUI_MVC.Models;

public class UserManagementViewModel
{
    public NewUserModel? NewUserModel { get; set; }
    public OrganizationClass? Organization { get; set; }
}

public class NewUserModel
{
    [Display(Name = "First Name")]
    public required string FirstName { get; set; }

    [Display(Name = "Last Name")]
    public required string LastName { get; set; }

    [EmailAddress] public required string Email { get; set; }

    [DataType(DataType.Password)]
    public required string Password { get; set; }

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Passwords do not match")]
    public required string ConfirmPassword { get; set; }
}