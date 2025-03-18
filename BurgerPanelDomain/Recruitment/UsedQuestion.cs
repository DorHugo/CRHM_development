using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BurgerPanelDomain.Recruitment;

public class UsedQuestion
{
    [Key]
    public Guid UsedQuestionId { get; set; } = Guid.NewGuid();
    
    public virtual QuestionGroup QuestionGroup { get; set; } = null!;
    public virtual Option Option { get; set; } = null!;
    public Guid QuestionGroupId { get; set; }
    public Guid OptionId { get; set; }
}