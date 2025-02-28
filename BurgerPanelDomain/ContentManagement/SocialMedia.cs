namespace BurgerPanelDomain.ContentManagement;

public class SocialMedia
{
    public SocialMedia()
    {
    }

    public SocialMedia(Guid postId, string content, string platform, DateTime scheduledAt)
    {
        PostId = postId;
        Content = content;
        Platform = platform;
        ScheduledAt = scheduledAt;
    }

    private Guid PostId { get; set; }
    private string Content { get; set; }
    private string Platform { get; set; }
    private DateTime ScheduledAt { get; set; }
}