using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.ContentManagement;

public class Document
{
    public Document(Guid documentId, string title, PanelClass panel, Guid panelId,
        Visibility visibility,byte[] pdfData, DateTime dateCreated)
    {
        DocumentId = documentId;
        Title = title;
        Visibility = visibility;
        Panel = panel;
        PanelId = panelId;
        PdfData = pdfData;
        CreatedAt = dateCreated;
    }

    public Document()
    {
    }

    [Key] [Required] public Guid DocumentId { get; set; }
    public string Title { get; set; }
    [Required]
    public Guid PanelId { get; set; }
    [Required]
    public byte[] PdfData { get; set; }
    public DateTime CreatedAt { get; set; }
    public PanelClass Panel { get; set; }
    public Visibility Visibility { get; set; }
}