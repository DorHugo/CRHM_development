namespace BurgerPanelUI_MVC.Models.Dto;

public class CreatePanelDto
{
    public string Topic { get; set; }
    public string Objective { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}