using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class QuestionGroup
{
    [Key] [Required] public Guid QuestionGroupId { get; set; }
    [Required] public required List<Question> Questions { get; set; }
    public List<Recruitment> RecruitmentsWithDefaultQuestions { get; set; } = new();
    public List<Recruitment> RecruitmentsWithExtraQuestions { get; set; } = new();

    public int Percentage { get; set; }

    public QuestionGroup()
    {
        QuestionGroupId = Guid.NewGuid();
    }
}