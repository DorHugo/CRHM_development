using System.Net;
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
        ILogger<TenantMiddleware> logger, ITenantManager tenantManager)
    {
        _tenantContext = tenantContext;
        _logger = logger;
        _tenantManager = tenantManager;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        if (path.StartsWith("/dist/") || path.StartsWith("/lib/") || path.StartsWith("/css/") ||
            path.StartsWith("/js/") || path.StartsWith("/health"))
        {
            _logger.LogDebug($"Skipping tenant middleware for static resource or health check: {path}");
            await next(context);
            return;
        }

        _logger.LogDebug($"Original request path: {path}");

        // Always try to load Default tenant first as a fallback
        var defaultTenant = await _tenantManager.FindByTenantIdAsync("Default");
        if (defaultTenant != null)
            _logger.LogDebug("Default tenant found - will be used as fallback if no other tenant is identified");
        // Don't set the tenant context yet - we'll do that later if needed
        else
            _logger.LogWarning("Default tenant not found in database!");

        // Important: Don't exit early if tenant context already exists - we need to respect
        // the priority order and session updates every time

        string tenantId = null;

        // Check session first
        tenantId = context.Session.GetString("CurrentTenantId");
        if (!string.IsNullOrEmpty(tenantId)) _logger.LogInformation($"Retrieved tenant ID from session: {tenantId}");

        // Path-based tenant has second priority
        var pathSegments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        _logger.LogInformation($"Path segments count: {pathSegments.Length}");

        if (pathSegments.Length > 0)
        {
            var potentialTenantId = pathSegments[0];
            _logger.LogInformation($"Potential tenant ID from path: {potentialTenantId}");

            // Make an asynchronous call and properly await it
            var tenantFromPath = await _tenantManager.FindByTenantIdAsync(potentialTenantId);
            if (tenantFromPath != null)
            {
                if (!string.IsNullOrEmpty(tenantId) &&
                    !tenantId.Equals(potentialTenantId, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning(
                        $"Path tenant '{potentialTenantId}' doesn't match session tenant '{tenantId}'. Session has priority.");

                    var newPath = $"/{tenantId}/{string.Join("/", pathSegments.Skip(1))}";
                    _logger.LogInformation($"Redirecting to correct tenant path: {newPath}");
                    context.Response.Redirect(newPath);
                    return;
                }
                else if (string.IsNullOrEmpty(tenantId))
                {
                    tenantId = potentialTenantId;
                    _logger.LogInformation($"Using tenant ID from path: {tenantId}");

                    context.Session.SetString("CurrentTenantId", tenantId);
                }
            }
        }

        // User claim has third priority
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var tenantClaim = context.User.Claims.FirstOrDefault(c => c.Type == "TenantId");
            if (tenantClaim != null)
            {
                var claimTenantId = tenantClaim.Value;
                _logger.LogInformation($"Tenant ID from claims: {claimTenantId}");

                if (!string.IsNullOrEmpty(tenantId) &&
                    !tenantId.Equals(claimTenantId, StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogWarning(
                        $"Claim tenant '{claimTenantId}' doesn't match active tenant '{tenantId}'. This may indicate stale claims.");
                }
                else if (string.IsNullOrEmpty(tenantId))
                {
                    tenantId = claimTenantId;
                    context.Session.SetString("CurrentTenantId", tenantId);
                }
            }
        }

        // Host-based tenant has lowest priority
        var host = context.Request.Host.Host;
        _logger.LogInformation($"Checking host: {host}");

        // Skip host-based tenant resolution for IP addresses
        if (string.IsNullOrEmpty(tenantId) && !IsIpAddressImproved(host))
        {
            // Only try to extract subdomain if there's actually a domain with dots
            if (host.Contains('.'))
            {
                var subdomain = host.Split('.')[0];
                _logger.LogInformation($"Checking subdomain: {subdomain}");

                var tenantFromHost = await _tenantManager.FindByTenantIdAsync(subdomain);
                if (tenantFromHost != null)
                {
                    tenantId = subdomain;
                    _logger.LogInformation($"Tenant ID from host: {tenantId}");
                    context.Session.SetString("CurrentTenantId", tenantId);
                }
            }
        }

        // Process valid tenant if found
        if (!string.IsNullOrEmpty(tenantId))
        {
            var matchingTenant = await _tenantManager.FindByTenantIdAsync(tenantId);

            if (matchingTenant != null)
            {
                _logger.LogInformation($"Setting tenant context to: {matchingTenant.Id}");
                _tenantContext.Tenant = matchingTenant;

                if (pathSegments.Length > 0 && pathSegments[0].Equals(tenantId, StringComparison.OrdinalIgnoreCase))
                {
                    var newPath = $"/{string.Join("/", pathSegments.Skip(1))}";
                    _logger.LogInformation($"Rewriting path from {context.Request.Path} to {newPath}");
                    context.Request.Path = newPath;
                }
                else if (context.Request.Method != HttpMethods.Post &&
                         !path.StartsWith($"/{tenantId}", StringComparison.OrdinalIgnoreCase) &&
                         !path.Equals("/", StringComparison.OrdinalIgnoreCase) &&
                         !path.Equals("", StringComparison.OrdinalIgnoreCase))
                {
                    var newPath = $"/{tenantId}{path}";
                    _logger.LogInformation($"Redirecting to include tenant in path: {newPath}");
                    context.Response.Redirect(newPath);
                    return;
                }

                await next(context);
                return;
            }
        }

        // Fall back to default tenant if no valid tenant was found
        _logger.LogInformation("No valid tenant found, falling back to default tenant");

        if (defaultTenant != null)
        {
            _tenantContext.Tenant = defaultTenant;
            _logger.LogInformation("Set tenant context to Default");

            // Store default tenant in session
            context.Session.SetString("CurrentTenantId", "Default");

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

    // Improved method to check if a hostname is an IP address
    private bool IsIpAddressImproved(string host)
    {
        _logger.LogDebug($"Checking if '{host}' is an IP address");

        // Try parsing as IPv4 or IPv6
        if (IPAddress.TryParse(host, out _))
        {
            _logger.LogInformation($"Host '{host}' is a valid IP address");
            return true;
        }

        // Check for typical IP address patterns (all digits and dots for IPv4)
        if (host.All(c => char.IsDigit(c) || c == '.'))
        {
            _logger.LogInformation($"Host '{host}' appears to be an IP address (digits and dots only)");
            return true;
        }

        // Check for IPv6 format (contains colons)
        if (host.Contains(':'))
        {
            _logger.LogInformation($"Host '{host}' appears to be an IPv6 address (contains colons)");
            return true;
        }

        _logger.LogDebug($"Host '{host}' is not an IP address");
        return false;
    }
}