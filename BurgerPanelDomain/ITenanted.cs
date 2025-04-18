namespace BurgerPanelDomain.User;

public interface ITenanted
{
    public string TenantId { get; set; }
}

public class TenantContext : ITenantContext
{
    public string? TenantId { get; set; }
}

public interface ITenantContext
{
    string? TenantId { get; set; }
}