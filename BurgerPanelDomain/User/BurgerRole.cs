using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelDomain.User;

public sealed class BurgerRole : Roles
{
    public BurgerRole(List<Feedback> feedbacks, string id)
    {
        Id = id;
        Feedbacks = feedbacks;
    }

    public BurgerRole()
    {
        Feedbacks = new List<Feedback>();
        Id = Guid.NewGuid().ToString();
    }

    public List<Feedback> Feedbacks { get; set; }
}