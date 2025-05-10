using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.Recruitment;

public class Recruitment
{
    public Recruitment()
    {
        RecruitmentId = Guid.NewGuid();
        DefaultQuestionsGroups = new ();
        Draws = new ();
        ExtraQuestions = new()
        {
            RecruitmentId = RecruitmentId,
            Name = "Extra Questions",
            isLotingGroup = false,
            isExtraQuestions = true
        };
    }

    public Recruitment(Guid recruitmentId, PanelClass panel, List<QuestionGroup> defaultQuestionsGroups,
        QuestionGroup extraQuestions, List<Draw> draws)
    {
        RecruitmentId = recruitmentId;
        Panel = panel;
        DefaultQuestionsGroups = defaultQuestionsGroups;
        ExtraQuestions = extraQuestions;
        Draws = draws;
    }

    public Recruitment(PanelClass panel, List<QuestionGroup> defaultQuestionsGroups)
    {
        RecruitmentId = Guid.NewGuid();
        Panel = panel;
        DefaultQuestionsGroups = defaultQuestionsGroups;
        Draws = new List<Draw>();
    }

    [Key] [Required] public Guid RecruitmentId { get; set; }
    public PanelClass? Panel { get; set; }
    public string? Gemeente { get; set; }
    public int? SizeOfRecruitment {get; set;}
    public List<QuestionGroup> DefaultQuestionsGroups { get; set; }
    public QuestionGroup? ExtraQuestions { get; set; }
    public List<Draw> Draws { get; set; }
}