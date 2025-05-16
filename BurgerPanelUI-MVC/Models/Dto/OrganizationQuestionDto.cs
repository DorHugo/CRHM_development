namespace BurgerPanelUI_MVC.Models.Dto;

public class OrganizationQuestionDto
{
    public Guid Id { get; set; }
    public string QuestionText { get; set; }
    public List<OrganizationOptionsDto> Options { get; set; } = new List<OrganizationOptionsDto>();
}

public class OrganizationOptionsDto
{
    public Guid OptionId { get; set; }
    public string OptionText { get; set; }
    public int Weight { get; set; }
}