using BurgerPanelDomain.ContentManagement;

public class VerslagenBeheerViewModel
{
    public Document NieuwVerslag { get; set; } = new();
    public IEnumerable<Document> Documenten { get; set; } = new List<Document>();
}