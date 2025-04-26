using BurgerPanelDomain;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Middleware;

public class TenantMiddleware : IMiddleware
{
    private readonly TenantContext _tenantContext;
    private readonly IOptionsSnapshot<AvailableTenants> _availableTenants;

    public TenantMiddleware(TenantContext tenantContext, IOptionsSnapshot<AvailableTenants> availableTenants)
    {
        _tenantContext = tenantContext;
        _availableTenants = availableTenants;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var host = context.Request.Host.Host;
        string? tenantId = null;
        
        if (host.Contains('.') && !char.IsDigit(host[0]))
        {
            tenantId = host.Split('.')[0];
        }
        
        if (string.IsNullOrEmpty(tenantId) || tenantId.Equals("www", StringComparison.OrdinalIgnoreCase))
        {
            var pathSegments = context.Request.Path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (pathSegments?.Length > 0)
            {
                var potentialTenantId = pathSegments[0];
                if (_availableTenants.Value.Tenants.Any(t => t.Id == potentialTenantId))
                {
                    tenantId = potentialTenantId;
                }
            }
        }

        if (!string.IsNullOrEmpty(tenantId))
        {
            var matchingTenant = _availableTenants.Value.Tenants.FirstOrDefault(t => t.Id == tenantId);
            if (matchingTenant != null)
            {
                _tenantContext.Tenant = matchingTenant;
                await next(context);
                return;
            }
        }

        var defaultTenant = _availableTenants.Value.Tenants.FirstOrDefault(t => t.Id == "Test");
        if (defaultTenant != null)
        {
            _tenantContext.Tenant = defaultTenant;
            await next(context);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status404NotFound;
    }
}