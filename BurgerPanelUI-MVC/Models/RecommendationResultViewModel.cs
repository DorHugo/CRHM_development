using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class RecommendationResultViewModel
{
    public Recommendation Recommendation { get; set; }
    public int TotalVotes { get; set; }
    public int YesVotes { get; set; }
    public int NoVotes { get; set; }
    public int AbstainVotes { get; set; }

    public double YesPercentage
        => TotalVotes == 0 ? 0 : Math.Round(YesVotes * 100.0 / TotalVotes, 1);

    public double NoPercentage
        => TotalVotes == 0 ? 0 : Math.Round(NoVotes * 100.0 / TotalVotes, 1);

    public double AbstainPercentage
        => TotalVotes == 0 ? 0 : Math.Round(AbstainVotes * 100.0 / TotalVotes, 1);
}