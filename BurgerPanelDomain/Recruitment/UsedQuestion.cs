using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Recruitment;

public sealed class UsedQuestion
{
    public UsedQuestion()
    {
        UsedQuestionId = Guid.NewGuid();
    }

    public UsedQuestion(QuestionGroup? questionGroup, Question question, Option option, UserClass? user)
    {
        QuestionGroup = questionGroup;
        Question = question;
        Option = option;
        User = user;
    }

    public Guid UsedQuestionId { get; set; }
    public QuestionGroup? QuestionGroup { get; set; }
    public Question Question { get; set; } = null!;
    public Option Option { get; set; } = null!;
    public UserClass? User { get; set; }
}