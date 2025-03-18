using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BurgerPanelDomain.Recruitment;

public class Option
{
    public Option(Guid optionId, string optionText)
    {
        OptionId = optionId;
        OptionText = optionText;
    }

    public Option(string optionText)
    {
        OptionText = optionText;
    }

    public Option()
    {
    }

    [Key] [Required] public Guid OptionId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter an option")]
    public string OptionText { get; set; }
    public virtual Question Question { get; set; }
    
    public Guid? QuestionId { get; set; }

}