// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable disable

using System.ComponentModel.DataAnnotations;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BurgerPanelUI_MVC.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly ILogger<LoginModel> _logger;
    private readonly MultiTenantSigninManager _signInManager;
    private readonly TenantContext _tenantContext;
    private readonly ITenantManager _tenantManager;
    private readonly UserManager _userManager;

    public LoginModel(
        MultiTenantSigninManager signInManager,
        ILogger<LoginModel> logger,
        UserManager userManager,
        TenantContext tenantContext, ITenantManager tenantManager)
    {
        _signInManager = signInManager;
        _logger = logger;
        _userManager = userManager;
        _tenantContext = tenantContext;
        _tenantManager = tenantManager;
    }

    [BindProperty] public InputModel Input { get; set; }

    public IList<AuthenticationScheme> ExternalLogins { get; set; }

    public string ReturnUrl { get; set; }

    [TempData] public string ErrorMessage { get; set; }

    public async Task OnGetAsync(string returnUrl = null)
    {
        if (!string.IsNullOrEmpty(ErrorMessage)) ModelState.AddModelError(string.Empty, ErrorMessage);

        returnUrl ??= Url.Content("~/");

        // Clear the existing external cookie to ensure a clean login process
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        if (ModelState.IsValid)
        {
            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, set lockoutOnFailure: true
            var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe,
                false);
            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in.");
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }

                var tenantId = user.TenantId;
                _logger.LogInformation($"User {user.Email} has tenantId: {tenantId}");

                var matchingTenant = await _tenantManager.FindByTenantIdAsync(tenantId);

                if (matchingTenant == null)
                {
                    _logger.LogWarning($"User {user.Email} has invalid tenantId: {tenantId}, falling back to Default");
                    tenantId = "Default";
                    matchingTenant = await _tenantManager.FindByTenantIdAsync(tenantId);
                }

                // Set both session and tenant context
                HttpContext.Session.SetString("CurrentTenantId", tenantId);
                _tenantContext.Tenant = matchingTenant;
                _logger.LogInformation($"Set tenant context to: {tenantId}");

                returnUrl = EnsureTenantIdInPath(returnUrl, tenantId);
                _logger.LogInformation($"Redirecting to: {returnUrl}");

                return LocalRedirect(returnUrl);
            }

            if (result.RequiresTwoFactor)
                return RedirectToPage("./LoginWith2fa",
                    new { ReturnUrl = returnUrl, Input.RememberMe });

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out.");
                return RedirectToPage("./Lockout");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }

        // If we got this far, something failed, redisplay form
        return Page();
    }

    private string EnsureTenantIdInPath(string returnUrl, string tenantId)
    {
        if (string.IsNullOrWhiteSpace(returnUrl)) return $"/{tenantId}";

        var path = returnUrl.TrimStart('/');
        var segments = path.Split('/');

        if (returnUrl.StartsWith("http://") || returnUrl.StartsWith("https://"))
        {
            var uri = new Uri(returnUrl);
            segments = uri.AbsolutePath.Trim('/').Split('/');
            return EnsureTenantInSegments(uri, segments, tenantId);
        }

        if (string.IsNullOrWhiteSpace(path)) return $"/{tenantId}";

        var existingTenantInPath = _tenantManager.FindByTenantIdAsync(segments[0]).GetAwaiter().GetResult() != null;

        if (existingTenantInPath)
            segments[0] = tenantId;
        else
            segments = new[] { tenantId }.Concat(segments).ToArray();

        return $"/{string.Join("/", segments)}";
    }

    private string EnsureTenantInSegments(Uri uri, string[] segments, string tenantId)
    {
        if (segments.Length == 0 || string.IsNullOrEmpty(segments[0]))
        {
            return new Uri(uri, $"/{tenantId}/").ToString();
        }

        var existingTenantInPath = _tenantManager.FindByTenantIdAsync(segments[0]).GetAwaiter().GetResult() != null;

        if (existingTenantInPath)
        {
            segments[0] = tenantId;
        }
        else
        {
            segments = new[] { tenantId }.Concat(segments).ToArray();
        }

        var newPath = $"/{string.Join("/", segments)}";
        return new Uri(uri, newPath).ToString();
    }

    public class InputModel
    {
        [Required] [EmailAddress] public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me?")] public bool RememberMe { get; set; }
    }
}