using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class UsedOption
{
    [Key]
    public Guid UsedQuestionId { get; set; } = Guid.NewGuid();
    
    public virtual Option Option { get; set; } = null!;
    
    public Guid OptionId { get; set; }
}