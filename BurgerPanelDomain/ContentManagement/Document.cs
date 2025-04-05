using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.ContentManagement;

public class Document
{
    public Document(Guid documentId, string title, string content, string fileType, string filePath, PanelClass panel, Guid panelId,
        Visibility visibility)
    {
        DocumentId = documentId;
        Title = title;
        Content = content;
        FileType = fileType;
        FilePath = filePath;
        Visibility = visibility;
        Panel = panel;
        PanelId = panelId;
    }

    public Document()
    {
    }

    [Key] [Required] public Guid DocumentId { get; set; }

    public string Title { get; set; }
    public string Content { get; set; }
    public string FileType { get; set; }
    public string FilePath { get; set; }
    [Required]
    public Guid PanelId { get; set; }
    
    public PanelClass Panel { get; set; }
    public Visibility Visibility { get; set; }
}