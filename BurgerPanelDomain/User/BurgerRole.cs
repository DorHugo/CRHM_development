using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelDomain.User;

public sealed class BurgerRole : Roles
{
    public BurgerRole(List<Feedback> feedbacks) : base("Burger")
    {
        Feedbacks = feedbacks;
    }

    public BurgerRole() : base("Burger")
    {
        Feedbacks = new List<Feedback>();
    }

    public List<Feedback> Feedbacks { get; set; }
}