using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class QuestionGroup
{
    [Key] [Required] public Guid QuestionGroupId { get; set; }
    [Required] public List<Question> Questions { get; set; } = [];
    
    public Recruitment? Recruitment { get; set; }
    public string? Name { get; set; }
    public List<Code> Codes { get; set; } = [];

    public int Percentage { get; set; }

    public QuestionGroup()
    {
        QuestionGroupId = Guid.NewGuid();
    }
    public void AddCode(Code code)
    {
        Codes.Add(code);
    }
}