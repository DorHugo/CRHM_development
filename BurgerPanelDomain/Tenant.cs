using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BurgerPanelDomain;

public class Tenant
{
    public string Id { get; set; }
    public string Name { get; set; }
}

public class TenantContextAccessor
{
    public Tenant Tenant { get; set; }
}

public class AvailableTenants
{
    public const string SectionName = nameof(AvailableTenants);
    public Tenant[] Tenants { get; set; }
}

public static class TenantContextAccessorExtensions
{
    public static IServiceCollection AddTenantContext(this IServiceCollection services)
    {
        services.AddScoped<TenantContextAccessor>();
        services.AddTransient<Tenant>(p => p.GetRequiredService<TenantContextAccessor>().Tenant ?? new Tenant());
        services.AddSingleton<IConfigureOptions<AvailableTenants>, AvailableTenantsSetup>();
        return services;
    }
}

public class AvailableTenantsSetup(IConfiguration configuration) : IConfigureOptions<AvailableTenants>
{
    public void Configure(AvailableTenants options)
    {
        configuration.GetSection(AvailableTenants.SectionName).Bind(options);
    }
}

public class TenantContext
{
    public Tenant Tenant { get; set; } = new();
}