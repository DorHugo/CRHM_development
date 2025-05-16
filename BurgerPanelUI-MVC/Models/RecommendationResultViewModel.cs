using BurgerPanelDomain.Panel;

namespace BurgerPanelUI_MVC.Models;

public class RecommendationResultViewModel
{
    public Recommendation Recommendation { get; set; }
    public int TotalVotes { get; set; }
    public int YesVotes { get; set; }
    public int NoVotes { get; set; }
    public int AbstainVotes { get; set; }
    public double YesPercentage => TotalVotes > 0 ? Math.Round((YesVotes / (double)TotalVotes) * 100, 1) : 0;
    public double NoPercentage => TotalVotes > 0 ? Math.Round((NoVotes / (double)TotalVotes) * 100, 1) : 0;
    public double AbstainPercentage => TotalVotes > 0 ? Math.Round((AbstainVotes / (double)TotalVotes) * 100, 1) : 0;
}