using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionDto
{ 
    public Guid QuestionId { get; set; }
    public string QuestionText { get; set; }
    public IEnumerable<OptionsInfo> OptionIds { get; set; } 
    
    public Guid OptionId { get; set; }
}

public class OptionsInfo
{
        public string text { get; set; }
        public string OptionIds { get; set; } 
}
    