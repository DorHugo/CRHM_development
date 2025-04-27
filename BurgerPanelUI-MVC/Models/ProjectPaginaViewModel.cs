using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelUI_MVC.Models;

public class ProjectPaginaViewModel
{
    public Guid PanelId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public IEnumerable<DocumentViewModel>? Documents { get; set; }
}

public class DocumentViewModel
{
    public string Title { get; set; }
    public string Content { get; set; }
}