namespace BurgerPanelUI_MVC.Models;

public class EmailViewModel
{
    public Guid RecruitmentId { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
}