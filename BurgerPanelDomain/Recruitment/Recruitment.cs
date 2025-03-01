using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.Recruitment;

public class Recruitment
{
    public Recruitment()
    {
    }

    public Recruitment(Guid id, PanelClass panel, List<QuestionGroup> defaultQuestions,
        List<QuestionGroup> extraQuestions, List<Draw> draws)
    {
        Id = id;
        Panel = panel;
        DefaultQuestions = defaultQuestions;
        ExtraQuestions = extraQuestions;
        Draws = draws;
    }

    public Recruitment(PanelClass panel, List<QuestionGroup> defaultQuestions, List<QuestionGroup> extraQuestions)
    {
        Id = Guid.NewGuid();
        Panel = panel;
        DefaultQuestions = defaultQuestions;
        ExtraQuestions = extraQuestions;
        Draws = new List<Draw>();
    }

    [Key] [Required] public Guid Id { get; set; }
    [Required] public PanelClass Panel { get; set; }
    public List<QuestionGroup> DefaultQuestions { get; set; }
    public List<QuestionGroup> ExtraQuestions { get; set; }
    public List<Draw> Draws { get; set; }
}