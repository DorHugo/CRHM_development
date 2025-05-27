using System.Security.Authentication;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Ticket;
using BurgerPanelUI_MVC.Models.TicketViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Authorize(Roles = "Admin")]
[Route("{tenant}/[controller]")]
public class AdminController(
    IOrganizationManager organizationManager,
    ITicketManager ticketManager,
    UserManager userManager,
    IEmailSender emailSender)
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
            
        var currentUser = await userManager.GetUserAsync(User) ?? throw new AuthenticationException("User is not found.");
        ticket.AssignedToUserId = currentUser.Id;
        ticket.Status = TicketStatus.Assigned;
        ticket.AssignedDate = DateTime.Now;
            
        bool succeeded = await ticketManager.ChangeAsync(ticket);
        if (!succeeded)
        {
            TempData["Error"] = "Something went wrong when claiming the ticket. Please try again later.";
            return RedirectToAction(nameof(Tickets), new { id = ticket.Id });
        }

        if (currentUser.Email is null)
        {
            TempData["Error"] = "There needs to be an email coupled with your account in order to claim a ticket.";
            return RedirectToAction(nameof(Tickets), new { id = ticket.Id });
        }
        
        TempData["Success"] = "Ticket has been successfully claimed!";
        await emailSender.SendEmailAsync(currentUser.Email, "You have succesfully claimed a ticket!", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"">
  <title>Ticket Geclaimd Bevestiging</title>
  <style>
    body {{
      font-family: Arial, sans-serif;
      background-color: #f4f4f4;
      margin: 0;
      padding: 0;
    }}
    .container {{
      background-color: #ffffff;
      width: 600px;
      margin: 30px auto;
      border-radius: 8px;
      box-shadow: 0 2px 5px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .header {{
      background-color: #28a745;
      color: #ffffff;
      padding: 20px;
      text-align: center;
    }}
    .header h1 {{
      margin: 0;
      font-size: 24px;
    }}
    .content {{
      padding: 20px;
      color: #333333;
      line-height: 1.6;
    }}
    .ticket-info {{
      background-color: #e9f7ef;
      border-left: 4px solid #28a745;
      padding: 15px;
      margin: 20px 0;
    }}
    .ticket-info p {{
      margin: 5px 0;
    }}
    .button {{
      display: inline-block;
      background-color: #28a745;
      color: #ffffff !important;
      text-decoration: none;
      padding: 10px 20px;
      border-radius: 4px;
      margin-top: 10px;
    }}
    .footer {{
      background-color: #eeeeee;
      text-align: center;
      padding: 15px;
      font-size: 12px;
      color: #666666;
    }}
  </style>
</head>
<body>
  <div class=""container"">
    <div class=""header"">
      <h1>Ticket succesvol geclaimd</h1>
    </div>
    <div class=""content"">
      <p>Beste {currentUser.UserName},</p>
      <p>Je hebt zojuist het volgende support ticket geclaimd:</p>
      <div class=""ticket-info"">
        <p><strong>Ticketnummer:</strong> {ticket.Id}</p>
        <p><strong>Onderwerp:</strong> {ticket.Subject}</p>
        <p><strong>Geclaimd door:</strong> {currentUser.UserName}</p>
        <p><strong>Claimdatum:</strong> {DateTime.Now:dd-MM-yyyy HH:mm}</p>
      </div>
      <p>Alvast bedankt voor je inzet!</p>
      <p>Met vriendelijke groet,<br>
      Het Support Team</p>
    </div>
    <div class=""footer"">
      Support Team &bull; E-mail: burgerpanelplatforminfo@gmail.com<br>
      &copy; 2025 samenbeslissen.be Alle rechten voorbehouden.
    </div>
  </div>
</body>
</html>");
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