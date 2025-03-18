using BurgerPanelDomain.Recruitment;

namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionGroupDto
{
    public string Name { get; set; }
    public int Percentage { get; set; }
    public List<QuestionDto> Questions { get; set; } = new();
    public List<OptionDto> Options { get; set; } = new(); // ✅ Separate options list
}



public class OptionDto
{
    public Guid OptionId { get; set; }
    public string OptionText { get; set; }
}

