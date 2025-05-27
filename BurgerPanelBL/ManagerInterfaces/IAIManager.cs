using BurgerPanelBL.ManagerImplementations;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IAiManager
{
    Task<string> SummarizeDocument(string documentText);
    Task<AiManager.SentimentResult> GetPriorityOfTicket(string description);
}