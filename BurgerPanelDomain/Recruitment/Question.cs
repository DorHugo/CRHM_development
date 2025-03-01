using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Question
{
    public Question(Guid id, string questionText, List<Option> options, Criteria? criteria)
    {
        Id = id;
        QuestionText = questionText;
        Options = options;
        Criteria = criteria;
    }

    public Question(string questionText, List<Option> options, Criteria? criteria)
    {
        Id = Guid.NewGuid();
        QuestionText = questionText;
        Options = options;
        Criteria = criteria;
    }

    public Question(string questionText)
    {
        Id = Guid.NewGuid();
        QuestionText = questionText;
        Options = new List<Option>();
    }

    [Key] [Required] public Guid Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the question")]
    public string QuestionText { get; set; }

    [Required] public List<Option> Options { get; set; }
    public Criteria? Criteria { get; set; }
}