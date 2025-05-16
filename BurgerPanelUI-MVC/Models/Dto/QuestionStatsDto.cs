namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionStatsDto
{
    public Guid QuestionId { get; set; }
    public string? QuestionText { get; set; }
    public int TotalAnswers { get; set; }
    public List<OptionStatsDto> Options { get; set; } = new();
}

public class OptionStatsDto
{
    public string? OptionText { get; set; }
    public int AmountChosen { get; set; }
}