using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.Recruitment;

public class Recruitment
{
    public Recruitment()
    {
        RecruitmentId = Guid.NewGuid();
        DefaultQuestionsGroups = new List<QuestionGroup>();
        IsFinished = false;
    }

    public Recruitment(Guid recruitmentId, PanelClass panel, List<QuestionGroup> defaultQuestionsGroups,
        QuestionGroup extraQuestions)
    {
        RecruitmentId = recruitmentId;
        Panel = panel;
        DefaultQuestionsGroups = defaultQuestionsGroups;
        ExtraQuestions = extraQuestions;
        IsFinished = false;
    }

    public Recruitment(PanelClass panel, List<QuestionGroup> defaultQuestionsGroups)
    {
        RecruitmentId = Guid.NewGuid();
        Panel = panel;
        DefaultQuestionsGroups = defaultQuestionsGroups;
        IsFinished = false;
    }

    [Key] [Required] public Guid RecruitmentId { get; set; }
    public PanelClass? Panel { get; set; }
    public bool IsFinished { get; set; }

    [StringLength(255)] public string? Gemeente { get; set; }

    public int? SizeOfRecruitment { get; set; }
    public List<QuestionGroup> DefaultQuestionsGroups { get; set; }
    public QuestionGroup? ExtraQuestions { get; set; }
}