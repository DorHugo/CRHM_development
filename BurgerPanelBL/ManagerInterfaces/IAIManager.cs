namespace BurgerPanelBL.ManagerInterfaces;

public interface IAiManager
{
    Task<string> SummarizeDocument(string documentText);
}