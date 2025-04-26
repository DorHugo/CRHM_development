using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Option
{
    public Option(Guid optionId, string optionText)
    {
        OptionId = optionId;
        OptionText = optionText;
    }

    public Option(string optionText, int order = 0)
    {
        OptionText = optionText;
        OptionId = Guid.NewGuid();
        Order = order;
    }


    public Option()
    {
    }

    [Key] [Required] public Guid OptionId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter an option")]
    public string OptionText { get; set; }
    public int? Order { get; set; }
    public virtual Question Question { get; set; }
    public Guid? QuestionId { get; set; }

}