using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionDto
{ 
    public string QuestionId { get; set; }
    public string QuestionText { get; set; }
    public List<OptionsInfo> OptionIds { get; set; } = new(); 
}

public class OptionsInfo
{
        public string text { get; set; }
        public string OptionIds { get; set; } 
}
    