using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain;

public class WebTextStorage
{
    public WebTextStorage(string nameId, string tekst, WebPage webPageType)
    {
        NameId = nameId;
        Tekst = tekst;
        WebPageType = webPageType;
        WebTextStorageId = Guid.NewGuid();
    }
    public WebTextStorage()
    {
        WebTextStorageId = Guid.NewGuid();
    }

    public Guid WebTextStorageId { get; set; }
    [Required]
    public string NameId { get; set; }
    public WebPage WebPageType { get; set; }
    public string Tekst { get; set; }
}