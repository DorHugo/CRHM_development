namespace BurgerPanelUI_MVC.Models.Dto;

public class GegevensDto
{
    public bool Meedoen { get; set; }
    public string Voornaam { get; set; }
    public string Achternaam { get; set; }
    public string Email { get; set; }
    public string Geboortedatum { get; set; }
    public Guid RecruitmentId { get; set; }
    public List<ExtraQuestionAnswerDto> ExtraQuestionsAntwoorden { get; set; } = new();
    public string Code { get; set; }
}

public class ExtraQuestionAnswerDto
{
    public Guid QuestionId { get; set; }
    public Guid OptionId { get; set; }
}