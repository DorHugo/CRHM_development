using BurgerPanelDomain.Recruitment;

namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionGroupDto
{
    public string Name { get; set; }
    public int Percentage { get; set; }
    public List<Question> Questions { get; set; } = new();
}

public class QuestionOptionPairDto
{
    public string? QuestionId { get; set; }
    public IEnumerable<OptionsInfo> OptionIds { get; set; }
}
