using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Ticket;

namespace BurgerPanelUI_MVC.Models.TicketViewModels;

public class CreateTicketViewModel
{
    public CreateTicketViewModel()
    {
    }

    public CreateTicketViewModel(string subject, string description, string name, string email, string phone)
    {
        Subject = subject;
        Description = description;
        Name = name;
        Email = email;
        Phone = phone;
    }

    [Required(ErrorMessage = "Subject is required")]
    [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
    [Display(Name = "Subject")]
    public string Subject { get; set; }
        
    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    [Display(Name = "Description")]
    public string Description { get; set; }
        
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
    [Display(Name = "Your Name")]
    public string Name { get; set; }
        
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    [Display(Name = "Email Address")]
    public string Email { get; set; }
        
    [Phone(ErrorMessage = "Invalid phone number")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
    [Display(Name = "Phone Number (Optional)")]
    public string? Phone { get; set; }
}