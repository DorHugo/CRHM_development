using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Ticket;
using BurgerPanelUI_MVC.Models.TicketViewModels;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Route("{tenant}/[controller]")]
public class TicketController(ITicketManager ticketManager, IAiManager aiManager, IEmailSender emailSender) : Controller
{
    [HttpGet("[action]")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost("[action]")]
    public async Task<IActionResult> CreateTicket(CreateTicketViewModel ticketViewModel)
    {
        try
        {
            if (ModelState.IsValid)
            {
                var aiResult = await aiManager.GetPriorityOfTicket(ticketViewModel.Description);
                await ticketManager.AddAsync(t =>
                {
                    t.Subject = ticketViewModel.Subject;
                    t.Description = ticketViewModel.Description;
                    t.Name = ticketViewModel.Name;
                    t.Email = ticketViewModel.Email;
                    t.Phone = ticketViewModel.Phone;
                    t.Priority = Enum.Parse<TicketPriority>(aiResult.Priority);
                    t.CreatedDate = DateTime.UtcNow;
                    t.Status = TicketStatus.Open;
                    t.SentimentExplanation = aiResult.Explanation;
                    t.SentimentScore = aiResult.Score;
                });

                await emailSender.SendEmailAsync(ticketViewModel.Email, "Je ticket is succesvol aangemaakt!",
                    $"<!DOCTYPE html>\n<html lang=\"nl\">\n<head>\n  <meta charset=\"UTF-8\">\n  <title>Support Ticket Update</title>\n  <style>\n    body {{\n      font-family: Arial, sans-serif;\n      background-color: #f4f4f4;\n      margin: 0;\n      padding: 0;\n    }}\n    .container {{\n      background-color: #ffffff;\n      width: 600px;\n      margin: 30px auto;\n      border-radius: 8px;\n      box-shadow: 0 2px 5px rgba(0,0,0,0.1);\n      overflow: hidden;\n    }}\n    .header {{\n      background-color: #004aad;\n      color: #ffffff;\n      padding: 20px;\n      text-align: center;\n    }}\n    .header h1 {{\n      margin: 0;\n      font-size: 24px;\n    }}\n    .content {{\n      padding: 20px;\n      color: #333333;\n      line-height: 1.6;\n    }}\n    .ticket-info {{\n      background-color: #f0f8ff;\n      border-left: 4px solid #004aad;\n      padding: 15px;\n      margin: 20px 0;\n    }}\n    .ticket-info p {{\n      margin: 5px 0;\n    }}\n    .button {{\n      display: inline-block;\n      background-color: #004aad;\n      color: #ffffff !important;\n      text-decoration: none;\n      padding: 10px 20px;\n      border-radius: 4px;\n      margin-top: 10px;\n    }}\n    .footer {{\n      background-color: #eeeeee;\n      text-align: center;\n      padding: 15px;\n      font-size: 12px;\n      color: #666666;\n    }}\n  </style>\n</head>\n<body>\n  <div class=\"container\">\n    <div class=\"header\">\n      <h1>Update Support Ticket</h1>\n    </div>\n    <div class=\"content\">\n      <p>Beste {ticketViewModel.Name},</p>\n      <p>Hartelijk dank voor je bericht. We willen je graag op de hoogte brengen van de status van je support ticket.</p>\n      <div class=\"ticket-info\">\n        <p><strong>Status:</strong> {nameof(TicketStatus.Open)}</p>\n        <p><strong>Datum aangemaakt:</strong> {TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Central European Standard Time"))}</p>\n      </div>\n      <p>{ticketViewModel.Subject}</p>\n      <p>Als je nog vragen hebt of verdere hulp nodig hebt, klik dan op de onderstaande knop of reageer simpelweg op deze e-mail. Wij zullen zodra dat wij kunnen contact met u opnemen om jouw probleem te verhelpen!</p>\n      <p>Met vriendelijke groet,<br>\n      Het Support Team</p>\n    </div>\n    <div class=\"footer\">\n      Support Team  &bull; E-mail: burgerpanelplatforminfo@gmail.com<br>\n      &copy; 2025 samenbeslissen.be Alle rechten voorbehouden.\n    </div>\n  </div>\n</body>\n</html>");
                return RedirectToAction("Success");
            }
        }
        catch (Exception)
        {
            // ignored
        }
        TempData["Error"] = "Gelieve uw ticket opnieuw proberen aan te maken.";
        return RedirectToAction(nameof(Create));
    }

    [HttpGet("[action]")]
    public IActionResult Success()
    {
        return View();
    }
}