namespace BurgerPanelUI_MVC.Models.Dto;

public class TimeLineDto
{
    public string? Title { get; set; }
    public string? Context { get; set; }
    public DateTime PostTime { get; set; }
    public Guid? BidningId { get; set; }
    public string? BindingName { get; set; }
}