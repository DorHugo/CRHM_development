using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain;

namespace BurgerPanelUI_MVC.Middleware;

public class TenantMiddleware : IMiddleware
{
    private readonly ILogger<TenantMiddleware> _logger;
    private readonly TenantContext _tenantContext;
    private readonly ITenantManager _tenantManager;

    public TenantMiddleware(
        TenantContext tenantContext,
        ILogger<TenantMiddleware> logger,
        ITenantManager tenantManager)
    {
        _tenantContext = tenantContext;
        _logger = logger;
        _tenantManager = tenantManager;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        _logger.LogDebug($">>> RAW PATH: '{path}'");

        // Skip health check endpoint early
        if (path.TrimEnd('/').Equals("/_health", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogDebug(">>> Skipping /health!");
            await next(context);
            return;
        }
        
        // Skip static resources
        if (path.StartsWith("/dist/") || path.StartsWith("/lib/") ||
            path.StartsWith("/css/") || path.StartsWith("/js/"))
        {
            await next(context);
            return;
        }

        _logger.LogDebug($"Original request path: {path}");

        string tenantId = null;
        var pathSegments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        // 1) Check session for existing tenant
        var sessionTenant = context.Session.GetString("CurrentTenantId");
        if (!string.IsNullOrEmpty(sessionTenant) &&
            await _tenantManager.FindByTenantIdAsync(sessionTenant) != null)
        {
            tenantId = sessionTenant;
            _logger.LogInformation($"Tenant from session: {tenantId}");
        }

        // 2) If no session tenant, check path segment
        if (tenantId == null && pathSegments.Length > 0)
        {
            var candidate = pathSegments[0];
            if (await _tenantManager.FindByTenantIdAsync(candidate) != null)
            {
                tenantId = candidate;
                context.Session.SetString("CurrentTenantId", tenantId);
                _logger.LogInformation($"Tenant from path: {tenantId}");
            }
        }

        // 3) If still no tenant, check user claims
        if (tenantId == null && context.User.Identity?.IsAuthenticated == true)
        {
            var claimTenant = context.User.Claims.FirstOrDefault(c => c.Type == "TenantId")?.Value;
            if (!string.IsNullOrEmpty(claimTenant) &&
                await _tenantManager.FindByTenantIdAsync(claimTenant) != null)
            {
                tenantId = claimTenant;
                context.Session.SetString("CurrentTenantId", tenantId);
                _logger.LogInformation($"Tenant from claims: {tenantId}");
            }
        }

        // 4) If still no tenant, check host subdomain
        if (tenantId == null)
        {
            var host = context.Request.Host.Host;
            if (!string.IsNullOrEmpty(host) && host.Contains('.') && !char.IsDigit(host[0]))
            {
                var subdomain = host.Split('.')[0];
                if (await _tenantManager.FindByTenantIdAsync(subdomain) != null)
                {
                    tenantId = subdomain;
                    context.Session.SetString("CurrentTenantId", tenantId);
                    _logger.LogInformation($"Tenant from host: {tenantId}");
                }
            }
        }

        // 5) Fallback to default
        if (tenantId == null)
        {
            var defaultTenant = await _tenantManager.FindByTenantIdAsync("Default");
            if (defaultTenant != null)
            {
                tenantId = defaultTenant.Id;
                context.Session.SetString("CurrentTenantId", tenantId);
                _logger.LogInformation("Using Default tenant");
            }
        }

        if (tenantId == null)
        {
            _logger.LogWarning("No tenant found, returning 404");
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        // Set TenantContext
        _tenantContext.Tenant = await _tenantManager.FindByTenantIdAsync(tenantId);

            if (pathSegments.Length > 0 && pathSegments[0].Equals("Default", StringComparison.OrdinalIgnoreCase))
            {
                var newPath = $"/{string.Join("/", pathSegments.Skip(1))}";
                _logger.LogInformation($"Rewriting path from {context.Request.Path} to {newPath}");
                context.Request.Path = newPath;
            }

            await next(context);
            return;
        }

        _logger.LogWarning("No tenant found, including default. Returning 404.");
        context.Response.StatusCode = StatusCodes.Status404NotFound;
    }
}