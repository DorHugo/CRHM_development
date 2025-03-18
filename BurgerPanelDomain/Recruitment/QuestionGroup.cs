using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace BurgerPanelDomain.Recruitment;

public class QuestionGroup
{
    [Key] [Required] public Guid QuestionGroupId { get; set; }
    
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual Recruitment? Recruitment { get; set; }
    public Guid? RecruitmentId { get; set; }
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