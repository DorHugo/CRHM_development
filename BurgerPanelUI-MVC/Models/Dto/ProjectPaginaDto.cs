using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelUI_MVC.Models.Dto;

public class ProjectPaginaDto
{
    public Guid PanelId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public IEnumerable<DocumentViewModel>? Documents { get; set; }
    public IEnumerable<AanbevelingViewModel>? Aanbevelingen { get; set; }
}

public class DocumentViewModel
{
    public string? DocumentId { get; set; }
    public string? Title { get; set; }
    public string? Content { get; set; }
    public string? Visibility { get; set; }
    public string? ReleaseDate { get; set; }
}

public class AanbevelingViewModel
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? DueDate { get; set; }
    public int Votes { get; set; }
}