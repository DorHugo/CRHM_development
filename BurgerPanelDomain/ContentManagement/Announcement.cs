namespace BurgerPanelDomain.ContentManagement;

public class Announcement
{
    public Announcement(Guid announcementId, string title, string message, DateTime createdAt)
    {
        AnnouncementId = announcementId;
        Title = title;
        Message = message;
        CreatedAt = createdAt;
    }

    public Announcement()
    {
    }

    private Guid AnnouncementId { get; set; }
    private string Title { get; set; }
    private string Message { get; set; }
    private DateTime CreatedAt { get; set; }
}