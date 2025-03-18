using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BurgerPanelDomain.Recruitment;

public class UsedQuestion
{
    [Key]
    public Guid UsedQuestionId { get; set; } = Guid.NewGuid();
    public virtual QuestionGroup QuestionGroup { get; set; } = null!;
    public Guid QuestionGroupId { get; set; }

    public UsedQuestion()
    {
        QuestionGroupId = Guid.NewGuid();
    }
}