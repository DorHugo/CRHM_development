namespace BurgerPanelBL.ManagerInterfaces;

public interface IAiManager
{
    Task<string> ProcessDocument(byte[] fileContent, string fileExtension);
}