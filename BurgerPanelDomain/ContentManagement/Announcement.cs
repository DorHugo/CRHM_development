using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.ContentManagement;

public class Announcement
{
    public Announcement( string title, string message, DateOnly createdAt, PanelClass panel)
    {
        AnnouncementId = new Guid();
        Title = title;
        Message = message;
        CreatedAt = createdAt;
        Panel = panel;
    }

    public Announcement()
    {
    }

    public Guid AnnouncementId { get; set; }
    [StringLength(255)]
    public string Title { get; set; }
    [StringLength(255)]
    public string Message { get; set; }
    public PanelClass Panel { get; set; }
    public DateOnly CreatedAt { get; set; }
}