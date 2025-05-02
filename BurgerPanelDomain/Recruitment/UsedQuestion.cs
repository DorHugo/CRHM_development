using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BurgerPanelDomain.User;

namespace BurgerPanelDomain.Recruitment;

public class UsedQuestion
{

    public virtual QuestionGroup QuestionGroup { get; set; } = null!;
    public virtual Question Question { get; set; } = null!;
    public virtual Option Option { get; set; } = null!;
    public virtual UserClass? User { get; set; }

    
    public UsedQuestion()
    {
    }
}