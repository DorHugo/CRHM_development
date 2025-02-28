using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelDomain.User;

public class BurgerRole : Roles
{
    public List<Feedback> Feedbacks { get; set; }

    public BurgerRole(List<Feedback> feedbacks, Guid id)
    {
        Id = id;
        Feedbacks = feedbacks;
    }

    public BurgerRole()
    {
        Feedbacks = new List<Feedback>();
        Id = Guid.NewGuid();
    }
}