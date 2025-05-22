using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Panel;

public class Vote
{
    public Vote(VoteType voted, Guid recommendationId, Guid userId, string? comment)
    {
        VoteId = Guid.NewGuid();
        Voted = voted;
        RecommendationId = recommendationId;
        UserId = userId;
        Comment = comment;
    }

    public Vote()
    {
    }

    [Key] [Required] public Guid VoteId { get; set; }
    [Required] public VoteType Voted { get; set; }
    [MaxLength(65)]
    public string? Comment { get; set; }  
    [Required] public Guid RecommendationId { get; set; }
    [Required] public Guid UserId { get; set; }
}