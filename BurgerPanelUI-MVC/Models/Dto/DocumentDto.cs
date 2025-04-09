using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.ContentManagement;
using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models.Dto;

public class DocumentDto
{
    public Guid PanelId { get; set; }

    public string Title { get; set; }

    public IFormFile PdfFile { get; set; }

    public DateTime CreatedAt { get; set; }

    public Visibility Visibility { get; set; }
}

