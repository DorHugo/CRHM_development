using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelUI_MVC.Models;

public class ProjectPaginaViewModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public List<Document> Documents { get; set; } = new ();
}