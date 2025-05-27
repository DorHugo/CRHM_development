using BurgerPanelDomain.Ticket;

namespace BurgerPanelUI_MVC.Models.TicketViewModels;

public class AdminTicketViewModel
{
    public AdminTicketViewModel()
    {
    }

    public AdminTicketViewModel(List<Ticket> tickets, bool showAllTickets, int totalTickets, int unassignedTickets,
        int assignedTickets, int closedTickets)
    {
        Tickets = tickets;
        ShowAllTickets = showAllTickets;
        TotalTickets = totalTickets;
        UnassignedTickets = unassignedTickets;
        AssignedTickets = assignedTickets;
        ClosedTickets = closedTickets;
    }

    public List<Ticket> Tickets { get; set; }
    public bool ShowAllTickets { get; set; }
    public int TotalTickets { get; set; }
    public int UnassignedTickets { get; set; }
    public int AssignedTickets { get; set; }
    public int ClosedTickets { get; set; }
}