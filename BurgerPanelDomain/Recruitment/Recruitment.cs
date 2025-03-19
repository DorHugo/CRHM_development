using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.Recruitment;

public class Recruitment
{
    public Recruitment()
    {
        RecruitmentId = Guid.NewGuid();
        DefaultQuestions = new ();
    }

    public Recruitment(Guid recruitmentId, PanelClass panel, List<QuestionGroup> defaultQuestions,
        QuestionGroup extraQuestions, List<Draw> draws)
    {
        RecruitmentId = recruitmentId;
        Panel = panel;
        DefaultQuestions = defaultQuestions;
        ExtraQuestions = extraQuestions;
        Draws = draws;
    }

    public Recruitment(PanelClass panel, List<QuestionGroup> defaultQuestions, QuestionGroup extraQuestions)
    {
        RecruitmentId = Guid.NewGuid();
        Panel = panel;
        DefaultQuestions = defaultQuestions;
        ExtraQuestions = extraQuestions;
        Draws = new List<Draw>();
    }

    [Key] [Required] public Guid RecruitmentId { get; set; }
    [Required] public PanelClass Panel { get; set; }
    public string? Gemeente { get; set; }
    public int? SizeOfRecruitment {get; set;}
    public List<QuestionGroup> DefaultQuestions { get; set; }
    public QuestionGroup ExtraQuestions { get; set; }
    public List<Draw> Draws { get; set; }
}