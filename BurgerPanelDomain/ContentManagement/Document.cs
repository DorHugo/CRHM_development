using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.ContentManagement;

public class Document
{
    public Document(Guid documentId, string title, PanelClass panel, Guid panelId,
        Visibility visibility, byte[] data, DateTime dateCreated, string fileType)
    {
        DocumentId = documentId;
        Title = title;
        Visibility = visibility;
        Panel = panel;
        PanelId = panelId;
        Data = data;
        CreatedAt = dateCreated;
        FileType = fileType;
    }

    public Document()
    {
    }

    [Key] [Required] public Guid DocumentId { get; set; }
    public string? FileType { get; set; }
    public string Title { get; set; }

    [Required] public Guid PanelId { get; set; }

    [Required] public byte[] Data { get; set; }

    public DateTime CreatedAt { get; set; }
    public PanelClass Panel { get; set; }
    public Visibility Visibility { get; set; }
}