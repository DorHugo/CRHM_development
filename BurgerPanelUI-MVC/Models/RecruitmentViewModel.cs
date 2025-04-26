using System.ComponentModel.DataAnnotations;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelUI_MVC.Models;


public class RecruitmentViewModel
{
    public Guid RecruitmentId { get; set; }
    public string? Gemeente {get; set;}
    public int? SizeOfRecruitment {get; set;}
    public string? QuestionGroupName { get; set; }
    public int? QuestionGroupPercentage { get; set; }
    public Guid? QuestionGroupId { get; set; }
    public IEnumerable<QuestionGroupInfo>? DefaultQuestionGroups { get; set; }
    public IEnumerable<QuestionGroupInfo>? ExtraQuestionGroups { get; set; }
    public IEnumerable<QuestionInfo>? DefaultQuestions {get; set;}
    public IEnumerable<QuestionInfo>? ExtraQuestions {get; set;}

}


public class QuestionInfo
{
    public Guid? QuestionId { get; set; }
    public string? QuestionText { get; set; }
    public IEnumerable<OptionsInfo>? OptionIds { get; set; }
}

public class OptionsInfo
{
        public string? Text { get; set; }
        public Guid? OptionIds { get; set; } 
}

public class QuestionGroupInfo
{
    public Guid? QuestionGroupId { get; set; }
    public string? QuestionGroupName { get; set; }
    public int? QuestionGroupPercentage { get; set; }
}
    