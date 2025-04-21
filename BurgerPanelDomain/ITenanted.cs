using BurgerPanelDomain.Organization;

namespace BurgerPanelDomain.User;

public interface ITenanted
{
    public string TenantId { get; set; }
}

public class TenantContext : ITenantContext
{
    public OrganizationClass OrganizationClass { get; set; } = new();
    
    public void Initialize(OrganizationClass organization)
    {
        OrganizationClass = organization ?? throw new ArgumentNullException(nameof(organization));
    }
}

public interface ITenantContext
{
    OrganizationClass OrganizationClass { get; set; }
    
    void Initialize(OrganizationClass organization);
}