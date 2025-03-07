using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.ContentManagement;

public class Document
{
    public Document(Guid documentId, string title, string content, string fileType, string filePath,
        Visibility visibility)
    {
        DocumentId = documentId;
        Title = title;
        Content = content;
        FileType = fileType;
        FilePath = filePath;
        this.visibility = visibility;
    }

    public Document()
    {
    }
    
    [Key]
    [Required]
    public Guid DocumentId { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string FileType { get; set; }
    public string FilePath { get; set; }
    public Visibility visibility { get; set; }
}