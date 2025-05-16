using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDomain.Recruitment;

public class Question
{
    
    public Question(Guid questionId, string questionText, List<Option> options, Criteria? criteria)
    {
        QuestionId = questionId;
        QuestionText = questionText;
        Options = options;
        //Criteria = criteria;
    }

    public Question(string questionText, List<Option> options, Criteria? criteria)
    {
        QuestionId = Guid.NewGuid();
        QuestionText = questionText;
        Options = options;
        //Criteria = criteria;
    }

    public Question(string questionText,List<Option> options)
    {
        QuestionId = Guid.NewGuid();
        QuestionText = questionText;
        Options = options;
    }

    public Question()
    {
        QuestionId = Guid.NewGuid();
    }



    [Key] [Required] public Guid QuestionId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the question")]
    public string QuestionText { get; set; }

    public Guid? QuestionGroupId { get; set; }
    
    public virtual QuestionGroup? QuestionGroup { get; set; }
    
    public Dictionary<Guid, Option> Choices { get; set; }
    public Enquete? Enquete { get; set; } // Foreign key (nullable)
    
    [Required]
    [JsonPropertyName("options")]
    public ICollection<Option> Options { get; set; } = new List<Option>();
    
    //public Criteria? Criteria { get; set; }
}