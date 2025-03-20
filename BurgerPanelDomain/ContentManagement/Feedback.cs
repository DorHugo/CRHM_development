using System.ComponentModel.DataAnnotations;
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

    [Key] [Required] public Guid FeedbackId { get; set; }

    public UserClass Author { get; set; }
    public Phase phase { get; set; }
    public string Message { get; set; }
    public int Rating { get; set; }
}