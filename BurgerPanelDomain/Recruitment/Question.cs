using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Question
{
    public Question(Guid questionId, string questionText, List<Option> options, Criteria? criteria)
    {
        QuestionId = questionId;
        QuestionText = questionText;
        Options = options;
        Criteria = criteria;
    }

    public Question(string questionText, List<Option> options, Criteria? criteria)
    {
        QuestionId = Guid.NewGuid();
        QuestionText = questionText;
        Options = options;
        Criteria = criteria;
    }

    public Question(string questionText,List<Option> options)
    {
        QuestionId = Guid.NewGuid();
        QuestionText = questionText;
        Options = options;
    }

    public Question()
    {
        
    }

    public Question()
    {
    }

    [Key] [Required] public Guid QuestionId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the question")]
    public string QuestionText { get; set; }

    public Guid? idQuestionGroup { get; set; }
    [Required] public List<Option> Options { get; set; } = new();
    public Criteria? Criteria { get; set; }
}