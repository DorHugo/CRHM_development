using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Recruitment;

public class OptionSelection
{
    public OptionSelection(Option option, Question question, UserClass? user)
    {
        Option = option;
        Question = question;
        User = user;
    }

    public OptionSelection()
    {
    }

    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Option Option { get; set; }
    public Question Question { get; set; }
    public UserClass? User { get; set; }
}