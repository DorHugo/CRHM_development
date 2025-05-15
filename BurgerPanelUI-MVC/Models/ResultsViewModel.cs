namespace BurgerPanelUI_MVC.Models;

public class ResultsViewModel
{
    public int TotalScore { get; set; }
    public string Recommendation { get; set; }
    public string RecommendationClass { get; set; }
    public List<AnsweredQuestionViewModel> AnsweredQuestions { get; set; } = new List<AnsweredQuestionViewModel>();
    public List<QuestionAnswerViewModel> Questions { get; set; } = new List<QuestionAnswerViewModel>();
}