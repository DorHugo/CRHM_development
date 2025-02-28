using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.ContentManagement;

public class Feedback
{
    public Feedback(Guid feedbackId, UserClass author, Phase phase, string message, int rating)
    {
        FeedbackId = feedbackId;
        Author = author;
        this.phase = phase;
        Message = message;
        Rating = rating;
    }

    public Feedback()
    {
    }

    private Guid FeedbackId { get; set; }
    private UserClass Author { get; set; }
    private Phase phase { get; set; }
    private string Message { get; set; }
    private int Rating { get; set; }
}