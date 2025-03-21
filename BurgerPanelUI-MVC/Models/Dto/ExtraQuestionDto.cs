namespace BurgerPanelUI_MVC.Models.Dto;

public class ExtraQuestionDto
{
    public string? Id { get; set; }
    public string Text { get; set; }
    public List<ExtraOptionsDto> Options { get; set; } = new List<ExtraOptionsDto>();
}

public class ExtraOptionsDto
{
    public string? Id { get; set; }
    public string Text { get; set; }
}