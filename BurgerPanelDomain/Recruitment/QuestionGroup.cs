using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class QuestionGroup : ITenanted
{
    public QuestionGroup()
    {
        QuestionGroupId = Guid.NewGuid();
    }

    [Key] [Required] public Guid QuestionGroupId { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    public virtual Recruitment? Recruitment { get; set; }
    public Guid? RecruitmentId { get; set; }
    public bool isLotingGroup { get; set; }
    public bool isExtraQuestions { get; set; }
    public string? Name { get; set; }
    public List<Code> Codes { get; set; } = new();

    public int? Percentage { get; set; }

    public string TenantId { get; set; }
}