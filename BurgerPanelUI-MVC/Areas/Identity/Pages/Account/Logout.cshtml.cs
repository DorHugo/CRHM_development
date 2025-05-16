// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable disable

using BurgerPanelBL;
using BurgerPanelDomain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace BurgerPanelUI_MVC.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LogoutModel : PageModel
{
    private readonly IOptionsSnapshot<AvailableTenants> _availableTenants;
    private readonly ILogger<LogoutModel> _logger;
    private readonly MultiTenantSigninManager _signInManager;
    private readonly TenantContext _tenantContext;

    public LogoutModel(
        MultiTenantSigninManager signInManager,
        ILogger<LogoutModel> logger,
        IOptionsSnapshot<AvailableTenants> availableTenants,
        TenantContext tenantContext)
    {
        _signInManager = signInManager;
        _logger = logger;
        _availableTenants = availableTenants;
        _tenantContext = tenantContext;
    }

    // Add OnGet method to handle GET requests
    public IActionResult OnGet()
    {
        _logger.LogInformation("Logout GET request received");
        // For security reasons, require POST for the actual logout
        // But render the logout confirmation page on GET
        return Page();
    }

    public async Task<IActionResult> OnPost(string returnUrl = null)
    {
        _logger.LogInformation("Logout POST request received");

        var currentTenantId = HttpContext.Session.GetString("CurrentTenantId") ?? "Default";
        _logger.LogInformation($"Logging out user with tenant ID: {currentTenantId}");

        await _signInManager.SignOutAsync();
        _logger.LogInformation("User logged out.");

        HttpContext.Session.Clear();

        var defaultTenant = _availableTenants.Value.Tenants.FirstOrDefault(t => t.Id == "Default");
        if (defaultTenant != null)
        {
            _tenantContext.Tenant = defaultTenant;
            HttpContext.Session.SetString("CurrentTenantId", "Default");
            _logger.LogInformation("Reset tenant context to Default after logout");
        }

        if (returnUrl != null)
        {
            if (returnUrl.StartsWith("/") &&
                !returnUrl.StartsWith($"/{currentTenantId}/", StringComparison.OrdinalIgnoreCase))
            {
                returnUrl = $"/{currentTenantId}{returnUrl}";
                _logger.LogInformation($"Adjusted return URL to include tenant: {returnUrl}");
            }

            return LocalRedirect(returnUrl);
        }

        return RedirectToPage("/Index", new { area = "" });
    }
}