using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Code
{
    public Code(QuestionGroup group, string value)
    {
        Value = value;
        Group = group;
        SignedUp = false;
        Participating = false;
        GroupId = group.QuestionGroupId;
    }

    public Code()
    {
        SignedUp = false;
        Participating = false;
    }

    [Key] public string Value { get; set; }

    public QuestionGroup Group { get; set; }

    public Guid GroupId { get; set; }
    public bool SignedUp { get; set; }
    public bool Participating { get; set; }
}