using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class QuestionGroup
{
    [Key] [Required] public Guid QuestionGroupId { get; set; }
    [Required] public required List<Question> Questions { get; set; }

    public int Percentage { get; set; }

    public QuestionGroup()
    {
        QuestionGroupId = Guid.NewGuid();
    }
}