using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Panel;

public class Vote
{
    public Vote(VoteType voted, Guid recommendationId, Guid userId)
    {
        VoteId = Guid.NewGuid();
        Voted = voted;
        RecommendationId = recommendationId;
        UserId = userId;
    }

    public Vote()
    {
    }

    [Key] [Required] public Guid VoteId { get; set; }
    [Required] public VoteType Voted { get; set; }
    [Required] public Guid RecommendationId { get; set; }
    [Required] public Guid UserId { get; set; }
}