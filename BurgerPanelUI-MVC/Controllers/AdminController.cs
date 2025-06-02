using System.Security.Authentication;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Ticket;
using BurgerPanelDomain.User;
using BurgerPanelUI_MVC.Models;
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
            tickets = await ticketManager.GetAllTicketsWithAssignedUser();
        else
            tickets = await ticketManager.GetAllTicketsThatAreOpenWithoutAnAssignedUser();
        
        tickets = tickets.OrderBy(t => t.Priority);
        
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
        if (ticket == null) return NotFound();

        return View(new TicketDetailsViewModel(ticket, ticket.AdminNotes));
    }

    [HttpPost("[action]/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClaimTicket(Guid id)
    {
        var ticket = await ticketManager.GetTicketWithAssignedUser(id);
        if (ticket == null) return NotFound();

        if (ticket.AssignedToUserId != null)
        {
            TempData["Error"] = "This ticket has already been claimed by another admin.";
            return RedirectToAction(nameof(Tickets));
        }

        var currentUser = await userManager.GetUserAsync(User) ??
                          throw new AuthenticationException("User is not found.");
        ticket.AssignedToUserId = currentUser.Id;
        ticket.Status = TicketStatus.Assigned;
        ticket.AssignedDate = DateTime.Now;

        var succeeded = await ticketManager.ChangeAsync(ticket);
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
        await emailSender.SendEmailAsync(currentUser.Email, "You have successfully claimed a ticket!", $@"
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
        if (ticket == null) return NotFound();

        ticket.AdminNotes = model.AdminNotes;
        ticket.Status = TicketStatus.InProgress;

        var succeeded = await ticketManager.ChangeAsync(ticket);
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
        if (ticket == null) return NotFound();

        ticket.Status = TicketStatus.Closed;
        ticket.ClosedDate = DateTime.Now;
        if (!string.IsNullOrEmpty(adminNotes)) ticket.AdminNotes = adminNotes;

        var succeeded = await ticketManager.ChangeAsync(ticket);

        if (!succeeded)
        {
            TempData["Error"] = "Something went wrong when closing the ticket. Please try again later.";
            return RedirectToAction(nameof(Tickets));
        }

        TempData["Success"] = "Ticket has been closed successfully!";
        return RedirectToAction(nameof(Tickets));
    }

    [HttpGet("[action]")]
    public async Task<IActionResult> Users(string searchTerm = "", int page = 1, int pageSize = 10)
    {
        var currentUser = await userManager.GetUserAsync(User);
        if (currentUser == null) return Unauthorized();
        var nonAdminUsers = await userManager.GetAllNonAdminUsers();
        if (!string.IsNullOrEmpty(searchTerm))
            nonAdminUsers = nonAdminUsers.Where(u => u.UserName != null && u.Email != null &&
                                                     (u.UserName.Trim().Contains(searchTerm.Trim()) ||
                                                      u.Email.Trim().Contains(searchTerm.Trim()) ||
                                                      (u.PhoneNumber ?? string.Empty).Contains(searchTerm)));

        var userClasses = nonAdminUsers as UserClass[] ?? nonAdminUsers.ToArray();
        var users = userClasses
            .OrderBy(u => u.UserName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserViewModel
            {
                Id = u.Id,
                UserName = u.UserName ?? "Username not found",
                Email = u.Email ?? "Email not found",
                PhoneNumber = u.PhoneNumber ?? "Phone number not found",
                EmailConfirmed = u.EmailConfirmed,
                PhoneNumberConfirmed = u.PhoneNumberConfirmed,
                LockoutEnd = u.LockoutEnd,
                AccessFailedCount = u.AccessFailedCount,
                TwoFactorEnabled = u.TwoFactorEnabled
            });

        var numberOfUsers = userClasses.Length;

        var model = new AdminUsersViewModel
        {
            Users = users.ToList(),
            SearchTerm = searchTerm,
            CurrentPage = page,
            PageSize = pageSize,
            TotalUsers = numberOfUsers,
            TotalPages = (int)Math.Ceiling((double)numberOfUsers / pageSize)
        };

        return View(model);
    }

    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuspendUser(string userId, int days = 30)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        // Check if user is admin
        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "Cannot suspend an admin user.";
            return RedirectToAction(nameof(Users));
        }

        var lockoutEnd = DateTimeOffset.UtcNow.AddDays(days);
        var result = await userManager.SetLockoutEndDateAsync(user, lockoutEnd);

        if (result.Succeeded)
            TempData["Success"] = $"User {user.UserName} has been suspended for {days} days.";
        else
            TempData["Error"] = "Failed to suspend user.";

        return RedirectToAction(nameof(Users));
    }

    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnsuspendUser(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        var result = await userManager.SetLockoutEndDateAsync(user, null);

        if (result.Succeeded)
            TempData["Success"] = $"User {user.UserName} has been unsuspended.";
        else
            TempData["Error"] = "Failed to unsuspend user.";

        return RedirectToAction(nameof(Users));
    }

    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        // Check if user is admin
        if (await userManager.IsInRoleAsync(user, "Admin"))
        {
            TempData["Error"] = "Cannot delete an admin user.";
            return RedirectToAction(nameof(Users));
        }

        var result = await userManager.DeleteAsync(user);

        if (result.Succeeded)
            TempData["Success"] = $"User {user.UserName} has been deleted successfully.";
        else
            TempData["Error"] = "Failed to delete user.";

        return RedirectToAction(nameof(Users));
    }

    [HttpPost("[action]")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetUserPassword(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction(nameof(Users));
        }

        // Generate a random password
        var newPassword = GenerateRandomPassword();
        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, newPassword);

        if (result.Succeeded)
        {
            TempData["Success"] = $"Password reset successful. New password: {newPassword}";
            await emailSender.SendEmailAsync(user.Email!, "Your password has been reset", $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
  <meta charset=""UTF-8"" />
  <title>Wachtwoord Resetten</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f4;
      font-family: Arial, sans-serif;
      color: #333333;
    }}
    .email-container {{
      max-width: 600px;
      margin: 40px auto;
      background-color: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .email-header {{
      background-color: #005b96;
      padding: 20px;
      text-align: center;
    }}
    .email-header h1 {{
      margin: 0;
      font-size: 24px;
      color: #ffffff;
      font-weight: normal;
    }}
    .email-body {{
      padding: 20px 30px;
      line-height: 1.6;
    }}
    .email-body p {{
      margin: 0 0 16px;
    }}
    .credential-box {{
      background-color: #f0f0f0;
      padding: 15px;
      border-radius: 4px;
      margin: 16px 0;
      font-family: monospace;
      font-size: 16px;
    }}
    .cta-button {{
      display: inline-block;
      margin: 20px 0;
      padding: 12px 24px;
      background-color: #007acc;
      color: #ffffff !important;
      text-decoration: none;
      border-radius: 4px;
      font-size: 16px;
      font-weight: bold;
    }}
    .cta-button:hover {{
      background-color: #005b96;
    }}
    .email-footer {{
      background-color: #f0f0f0;
      padding: 15px 30px;
      font-size: 14px;
      color: #777777;
    }}
    .email-footer p {{
      margin: 0;
    }}
  </style>
</head>

<body>
  <div class=""email-container"">
    <!-- Header -->
    <div class=""email-header"">
      <h1>Wachtwoord Resetten</h1>
    </div>

    <!-- Body -->
    <div class=""email-body"">
      <p>Geachte <strong>{user.UserName}</strong>,</p>

      <p>
        U ontvangt deze e-mail omdat uw wachtwoord is gereset. Hieronder vindt u uw nieuwe inloggegevens:
      </p>

      <div class=""credential-box"">
        <p><strong>Gebruikersnaam:</strong> {user.UserName}</p>
        <p><strong>Nieuw wachtwoord:</strong> {newPassword}</p>
      </div>

      <p>
        Klik op de knop hieronder om direct in te loggen met uw nieuwe wachtwoord:
      </p>

      <a 
        href=""{userManager.GetUrlForView("Account/Login")}"" 
        class=""cta-button""
        target=""_blank""
        rel=""noopener""
      >
        Inloggen
      </a>

      <p>
        Na het inloggen raden wij u aan het nieuwe wachtwoord te wijzigen naar een wachtwoord dat u zelf kiest. 
        U kunt dit doen via uw accountinstellingen.
      </p>

      <p>
        Als u geen wachtwoordreset heeft aangevraagd, neem dan zo snel mogelijk contact op met onze supportafdeling.
      </p>

      <p>
        Met vriendelijke groet,<br />
        Het Supportteam<br />
        <em>samen beslissen</em>
      </p>
    </div>

    <!-- Footer -->
    <div class=""email-footer"">
      <p>
        U ontvangt deze e-mail omdat er een wachtwoordreset is aangevraagd voor uw account. 
        Voor vragen kunt u contact opnemen via onze website of via de mail <a href=""mailto:burgerpanelplatforminfo@gmail.com"">burgerpanelplatforminfo@gmail.com</a>.
      </p>
    </div>
  </div>
</body>
</html>
");
        }
        else
            TempData["Error"] = "Failed to reset password.";

        return RedirectToAction(nameof(Users));
    }

    private string GenerateRandomPassword(int length = 12)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
        var random = new Random();
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}