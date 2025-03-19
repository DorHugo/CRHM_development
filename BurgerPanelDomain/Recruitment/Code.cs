using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Code
{
    public Code(QuestionGroup group, string value)
    {
        Value = value;
        Group = group;
        SignenUp = false;
        Participating = false;
    }

    public Code()
    {
        SignenUp = false;
        Participating = false;
    }

    [Key]
    public string Value { get; set; }

    [Required]
    public QuestionGroup Group { get; set; }
    public Guid GroupId { get; set; }
    public bool SignenUp { get; set; }
    public bool Participating { get; set; }

}