using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class UsedOption
{
    [Key]
    public Guid UsedQuestionId { get; set; } 
    
    public virtual Option Option { get; set; } = null!;
    
    public Guid OptionId { get; set; }

    public UsedOption()
    {
        UsedQuestionId = Guid.NewGuid();
    }
}