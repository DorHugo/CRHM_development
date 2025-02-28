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

    private Guid DocumentId { get; set; }
    private string Title { get; set; }
    private string Content { get; set; }
    private string FileType { get; set; }
    private string FilePath { get; set; }
    private Visibility visibility { get; set; }
}