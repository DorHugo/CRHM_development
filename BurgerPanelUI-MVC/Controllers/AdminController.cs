using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Ticket;
using BurgerPanelUI_MVC.Models.TicketViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize(Roles = "Admin")]
[Route("{tenant}/[controller]")]
public class AdminController(
    IOrganizationManager organizationManager,
    ITicketManager ticketManager,
    UserManager userManager)
    : Controller
{
    [HttpGet("[action]")]
    public ViewResult Questionnaire()
    {
        var questions = organizationManager.GetOrganizationQuestionsWithOptions().GetAwaiter().GetResult();
        return View(questions.ToList());
    }
    
    [HttpGet("[action]")]
    public async Task<IActionResult> Tickets(bool showAll = false)
    {
        IEnumerable<Ticket> tickets;
        if (showAll)
        {
            tickets = await ticketManager.GetAllTicketsWithAssignedUser();
        }
        else
        {
            tickets = await ticketManager.GetAllTicketsThatAreOpenWithoutAnAssignedUser();
        }

        return View(new AdminTicketViewModel(tickets.ToList(), showAll, await ticketManager.CountTickets(),
            await ticketManager.CountTickets(TicketStatus.Open),
            await ticketManager.CountTickets(TicketStatus.Assigned) +
            await ticketManager.CountTickets(TicketStatus.InProgress),
            await ticketManager.CountTickets(TicketStatus.Closed)));
    }
    
    [HttpGet("[action]/{id}")]
    public async Task<IActionResult> TicketDetails(Guid id)
    {
        var ticket = await ticketManager.GetTicketWithAssignedUser(id);
        if (ticket == null)
        {
            return NotFound();
        }
        
        return View(new TicketDetailsViewModel(ticket, ticket.AdminNotes));
    }
    
    [HttpPost("[action]/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClaimTicket(Guid id)
    {
        var ticket = await ticketManager.GetTicketWithAssignedUser(id);
        if (ticket == null)
        {
            return NotFound();
        }
            
        if (ticket.AssignedToUserId != null)
        {
            TempData["Error"] = "This ticket has already been claimed by another admin.";
            return RedirectToAction(nameof(Tickets));
        }
            
        var currentUserId = userManager.GetUserId(User);
        ticket.AssignedToUserId = currentUserId;
        ticket.Status = TicketStatus.Assigned;
        ticket.AssignedDate = DateTime.Now;
            
        bool succeeded = await ticketManager.ChangeAsync(ticket);
        if (!succeeded)
        {
            TempData["Error"] = "Something went wrong when claiming the ticket. Please try again later.";
            return RedirectToAction(nameof(Tickets), new { id = ticket.Id });
        }
                
        TempData["Success"] = "Ticket has been successfully claimed!";
        return RedirectToAction(nameof(TicketDetails), new { id = ticket.Id });
    }
    
    [HttpPost("[action]/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTicket(Guid id, TicketDetailsViewModel model)
    {
        var ticket = await ticketManager.GetByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
            
        ticket.AdminNotes = model.AdminNotes;
        ticket.Status = TicketStatus.InProgress;
            
        bool succeeded = await ticketManager.ChangeAsync(ticket);
        if (!succeeded)
        {
            TempData["Error"] = "Something went wrong when updating the ticket. Please try again later.";
            return RedirectToAction(nameof(TicketDetails), new { id = ticket.Id });
        }
        TempData["Success"] = "Ticket has been updated successfully!";
        return RedirectToAction(nameof(TicketDetails), new { id = ticket.Id });
    }
    
    [HttpPost("[action]/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CloseTicket(Guid id, string adminNotes = "")
    {
        var ticket = await ticketManager.GetByIdAsync(id);
        if (ticket == null)
        {
            return NotFound();
        }
            
        ticket.Status = TicketStatus.Closed;
        ticket.ClosedDate = DateTime.Now;
        if (!string.IsNullOrEmpty(adminNotes))
        {
            ticket.AdminNotes = adminNotes;
        }
            
        bool succeeded = await ticketManager.ChangeAsync(ticket);

        if (!succeeded)
        {
            TempData["Error"] = "Something went wrong when closing the ticket. Please try again later.";
            return RedirectToAction(nameof(Tickets));
        }
        
        TempData["Success"] = "Ticket has been closed successfully!";
        return RedirectToAction(nameof(Tickets));
    }
}