using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Ticket;

namespace BurgerPanelUI_MVC.Models.TicketViewModels;

public class TicketDetailsViewModel
{
    public TicketDetailsViewModel()
    {
    }

    public TicketDetailsViewModel(Ticket ticket, string? adminNotes)
    {
        Ticket = ticket;
        AdminNotes = adminNotes;
    }

    public Ticket Ticket { get; set; }
        
    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    [Display(Name = "Admin Notes")]
    public string? AdminNotes { get; set; }
}