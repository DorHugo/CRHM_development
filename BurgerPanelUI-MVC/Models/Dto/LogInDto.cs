using BurgerPanelDomain.Recruitment;

namespace BurgerPanelUI_MVC.Models.Dto;

public class LogInDto
{
    public string? PanelTopic { get; set; }
    public string? Gemeente { get; set; }
    public string? RecruitmentId { get; set; }
    public string? Geslacht { get; set; }
    public string? Code { get; set; }
    public QuestionGroup? ExtraQuestions { get; set; }
}