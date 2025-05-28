using BurgerPanelDomain.Recruitment;
using BurgerPanelUI_MVC.Models.Dto;

namespace BurgerPanelUI_MVC.Models;

public class LotingViewModel
{
    public Recruitment? Recruitment { get; set; }
    public List<QuestionStatsDto>? QuestionStats { get; set; } 
}