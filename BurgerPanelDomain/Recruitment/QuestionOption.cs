namespace BurgerPanelDomain.Recruitment;

public class QuestionOption
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }
    public Option Option { get; set; }
}