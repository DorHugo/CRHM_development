
using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Panel;


public class Recommendation
{
    public Recommendation(string title, string description, DateTime dueDate, List<Vote> votes, PanelClass panel, Guid panelId, string visibility, bool isFinished)
    {
        RecommendationId = Guid.NewGuid();
        Title = title;
        Description = description;
        DueDate = dueDate;
        Votes = votes;
        Panel = panel;
        PanelId = panelId;
        Visibility = visibility;
        IsFinished = isFinished;
    }


    public Recommendation()
    {
    }
    
    [Key] [Required] public Guid RecommendationId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
    public string Visibility { get; set; }
    public string? Decision { get; set; }
    public Boolean IsFinished { get; set; }

    public ICollection<Vote> Votes { get; set; }

    [Required] public PanelClass Panel { get; set; }

    [Required] public Guid PanelId { get; set; }
}