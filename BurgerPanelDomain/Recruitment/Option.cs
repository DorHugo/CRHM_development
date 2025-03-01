using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Option
{
    public Option(Guid id, string optionText)
    {
        Id = id;
        OptionText = optionText;
    }

    public Option(string optionText)
    {
        OptionText = optionText;
    }

    [Key] [Required] public Guid Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter an option")]
    public string OptionText { get; set; }
}