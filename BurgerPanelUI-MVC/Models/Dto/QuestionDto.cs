using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Recruitment;
using Microsoft.CodeAnalysis.Options;

namespace BurgerPanelUI_MVC.Models.Dto;

public class QuestionDto
{
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the question")]
    public string QuestionText { get; set; }

    [Required] public List<string> Options { get; set; }
}