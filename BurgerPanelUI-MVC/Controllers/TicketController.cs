using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain.Ticket;
using BurgerPanelUI_MVC.Models.TicketViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BurgerPanelUI_MVC.Controllers;

[Route("{tenant}/[controller]")]
public class TicketController(ITicketManager ticketManager, IAiManager aiManager) : Controller
{
    [HttpGet("[action]")]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost("[action]")]
    public async Task<IActionResult> CreateTicket(CreateTicketViewModel ticketViewModel)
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
                t.CreatedDate = DateTime.Now;
                t.Status = TicketStatus.Open;
                t.SentimentExplanation = aiResult.Explanation;
                t.SentimentScore = aiResult.Score;
            });
            
            TempData["Success"] = "Your ticket has been submitted successfully! We'll get back to you soon.";
            return RedirectToAction("Success");
        }
        
        return RedirectToAction(nameof(Create));
    }
    
    [HttpGet("[action]")]
    public IActionResult Success()
    {
        return View();
    }
}