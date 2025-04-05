using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models.Dto;

public class DocumentDto
{
    [Required]
    public string Title { get; set; }
    
    public string? Content { get; set; }

    [Required]
    public string FileType { get; set; }
    
    public string? FilePath { get; set; }
    [Required]
    public Guid PanelId { get; set; }
    
    public PanelClass Panel { get; set; }

    [Required]
    public Visibility Visibility { get; set; }
}