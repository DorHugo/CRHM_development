namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionGroupDto
{
    public string Name { get; set; }
    public int Percentage { get; set; }
    public List<QuestionOptionPairDto> Questions { get; set; } = new();
}

public class QuestionOptionPairDto
{
    public string? QuestionId { get; set; }
    public List<string>? OptionIds { get; set; } = new();
}
