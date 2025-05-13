using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDomain.Organization;

public class OrganizationOption : Option
{
    public OrganizationOption(Guid optionId, string optionText, int weight) : base(optionId, optionText)
    {
        Weight = weight;
    }

    public OrganizationOption(string optionText, int weight, int order = 0) : base(optionText, order)
    {
        Weight = weight;
    }

    public OrganizationOption()
    {
    }
    
    public int? Weight { get; set; }
}