using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Code
{
    public Code(QuestionGroup group, string value)
    {
        Value = value;
        Group = group;
    }

    public Code()
    {
    }

    [Key]
    public string Value { get; set; }

    [Required]
    public QuestionGroup Group { get; set; }
}