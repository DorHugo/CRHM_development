// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using BurgerPanelDomain.User; // Your User class namespace
using BurgerPanelBL; // Namespace for UserManager, MultiTenantSigninManager, TenantContext
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain; // Namespace for ITenantManager

namespace BurgerPanelUI_MVC.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ExternalLoginModel : PageModel
    {
        private readonly MultiTenantSigninManager _signInManager;
        private readonly UserManager _userManager; // Your custom UserManager
        private readonly IUserStore<UserClass> _userStore;
        private readonly ILogger<ExternalLoginModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly ITenantManager _tenantManager; // To find tenants
        private readonly TenantContext _tenantContext; // To set tenant after login

        public ExternalLoginModel(
            MultiTenantSigninManager signInManager,
            UserManager userManager, // Your custom UserManager
            IUserStore<UserClass> userStore,
            ILogger<ExternalLoginModel> logger,
            IEmailSender emailSender,
            ITenantManager tenantManager,
            TenantContext tenantContext)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _userStore = userStore;
            _logger = logger;
            _emailSender = emailSender;
            _tenantManager = tenantManager;
            _tenantContext = tenantContext;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ProviderDisplayName { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            // Add TenantId property if you need to capture it from the form
            // public string TenantId { get; set; }
        }

        public IActionResult OnGet() => RedirectToPage("./Login");

        // This action is called when the user clicks the "Login with Google" button
        public IActionResult OnPost(string provider, string returnUrl = null)
        {
            _logger.LogInformation("Received request to login with external provider: {Provider}", provider);
            // Request a redirect to the external login provider.
            var redirectUrl = Url.Page("./ExternalLogin", pageHandler: "Callback", values: new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
             _logger.LogInformation("Challenging external provider {Provider} with redirect URL: {RedirectUrl}", provider, redirectUrl);
            return new ChallengeResult(provider, properties);
        }

        // This action handles the callback from Google
        public async Task<IActionResult> OnGetCallbackAsync(string returnUrl = null, string remoteError = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (remoteError != null)
            {
                ErrorMessage = $"Error from external provider: {remoteError}";
                 _logger.LogWarning("External provider returned an error: {RemoteError}", remoteError);
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = "Error loading external login information.";
                _logger.LogWarning("Error loading external login information during callback.");
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }
             _logger.LogInformation("Successfully received external login info for provider: {LoginProvider}", info.LoginProvider);


            // Sign in the user with this external login provider if the user already has a login.
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded)
            {
                _logger.LogInformation("{Name} logged in with {LoginProvider} provider.", info.Principal.Identity.Name, info.LoginProvider);

                // === Tenant Handling after successful external login ===
                var user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                if (user != null) {
                    var tenantId = user.TenantId;
                    var matchingTenant = await _tenantManager.FindByTenantIdAsync(tenantId);

                    if (matchingTenant == null) {
                         _logger.LogWarning("User {Email} logged in via {Provider} has invalid tenantId: {TenantId}, falling back to Default", user.Email, info.LoginProvider, tenantId);
                         tenantId = "Default"; // Or your default tenant identifier
                         matchingTenant = await _tenantManager.FindByTenantIdAsync(tenantId);
                    }

                    HttpContext.Session.SetString("CurrentTenantId", tenantId);
                    _tenantContext.Tenant = matchingTenant; // Set tenant context
                     _logger.LogInformation("Set tenant context to: {TenantId} for user {Email}", tenantId, user.Email);

                    // Ensure tenant is in the return URL path (using your existing helper method logic)
                    returnUrl = EnsureTenantIdInPath(returnUrl, tenantId); // Adapt this logic if needed
                    _logger.LogInformation("Redirecting externally logged in user to: {ReturnUrl}", returnUrl);
                } else {
                    _logger.LogWarning("Could not find user for external login {LoginProvider} / {ProviderKey} after successful sign-in.", info.LoginProvider, info.ProviderKey);
                    // Decide on fallback behavior - maybe redirect to a generic landing page?
                    // returnUrl = "/"; // Example fallback
                }
                // === End Tenant Handling ===

                return LocalRedirect(returnUrl);
            }
            if (result.IsLockedOut)
            {
                 _logger.LogWarning("User account locked out.");
                return RedirectToPage("./Lockout");
            }
            else
            {
                // If the user does not have an account, then ask the user to create an account.
                _logger.LogInformation("External login provider {LoginProvider} authenticated user, but user does not exist or is not linked. Showing confirmation page.", info.LoginProvider);
                ReturnUrl = returnUrl;
                ProviderDisplayName = info.ProviderDisplayName;
                if (info.Principal.HasClaim(c => c.Type == ClaimTypes.Email))
                {
                    Input = new InputModel
                    {
                        Email = info.Principal.FindFirstValue(ClaimTypes.Email)
                        // Pre-populate TenantId here if possible/needed
                    };
                     _logger.LogInformation("Prefilled email '{Email}' from external provider {LoginProvider}.", Input.Email, info.LoginProvider);
                }
                return Page(); // Show the ExternalLogin.cshtml page to confirm/enter email
            }
        }

        // This action is called when the user submits the email form on the ExternalLogin page
        public async Task<IActionResult> OnPostConfirmationAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            // Get the information about the user from the external login provider
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                ErrorMessage = "Error loading external login information during confirmation.";
                 _logger.LogWarning("Error loading external login information during confirmation step.");
                return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
            }

            if (ModelState.IsValid)
            {
                // === Tenant Handling for New User ===
                // Determine the TenantId for the new user.
                // This is a placeholder - implement your actual tenant logic here.
                // Option 1: Use a default value (e.g., from Input if added to the form)
                // var tenantId = Input.TenantId ?? "Default";
                // Option 2: Derive from email domain?
                // Option 3: Assign a specific default tenant for external registrations?
                var tenantId = "Default"; // <<< --- !!! ADAPT THIS LOGIC !!!
                 var tenant = await _tenantManager.FindByTenantIdAsync(tenantId);
                 if (tenant == null) {
                      _logger.LogError("Cannot create external user. Configured default TenantId '{TenantId}' not found.", tenantId);
                      ModelState.AddModelError(string.Empty, "Unable to create account due to system configuration error.");
                      ProviderDisplayName = info.ProviderDisplayName; // Need to reset this for the page
                      ReturnUrl = returnUrl; // Need to reset this for the page
                      return Page();
                 }
                 _logger.LogInformation("Attempting to create new user with email {Email} for TenantId {TenantId} via external provider {LoginProvider}", Input.Email, tenantId, info.LoginProvider);
                // === End Tenant Handling ===

                var user = CreateUser();
                user.TenantId = tenantId; // Assign the determined TenantId
                 _logger.LogInformation("Created User instance for email {Email}, setting TenantId to {TenantId}", Input.Email, tenantId);


                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _userManager.SetEmailAsync(user, Input.Email); // Use UserManager's method which might update normalized email

                // You might want to copy other claims from 'info.Principal' like Name
                if (info.Principal.HasClaim(c => c.Type == ClaimTypes.GivenName))
                {
                    user.UserName += info.Principal.FindFirstValue(ClaimTypes.GivenName);
                }
                 if (info.Principal.HasClaim(c => c.Type == ClaimTypes.Surname))
                {
                    user.UserName += info.Principal.FindFirstValue(ClaimTypes.Surname);
                }
                user.UserName = user.UserName.Replace(" ", "");

                var result = await _userManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User created an account using {Name} provider.", info.LoginProvider);
                    result = await _userManager.AddLoginAsync(user, info); // Link the external login
                    if (result.Succeeded)
                    {
                         _logger.LogInformation("Successfully linked external login provider {LoginProvider} to user {Email}.", info.LoginProvider, user.Email);

                        // If account confirmation is required
                        if (_userManager.Options.SignIn.RequireConfirmedAccount)
                        {
                            _logger.LogInformation("Account confirmation required for user {Email}. Redirecting to registration confirmation page.", user.Email);
                            // Send confirmation email (optional - standard scaffold usually redirects to a page telling the user to check email)
                            /*
                            var userId = await _userManager.GetUserIdAsync(user);
                            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                            var callbackUrl = Url.Page(
                                "/Account/ConfirmEmail",
                                pageHandler: null,
                                values: new { area = "Identity", userId = userId, code = code },
                                protocol: Request.Scheme);

                            await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                                $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
                            */

                            // Redirect to a page indicating confirmation is required
                             return RedirectToPage("./RegisterConfirmation", new { Email = Input.Email, ReturnUrl = returnUrl });
                        }

                        // Sign in the user immediately if confirmation not required or after linking
                        await _signInManager.SignInAsync(user, isPersistent: false, info.LoginProvider);
                        _logger.LogInformation("User {Email} signed in after external registration with {LoginProvider}.", user.Email, info.LoginProvider);

                         // Set tenant context after successful registration and sign-in
                         HttpContext.Session.SetString("CurrentTenantId", user.TenantId);
                         _tenantContext.Tenant = tenant;
                         _logger.LogInformation("Set tenant context to: {TenantId} for newly registered user {Email}", user.TenantId, user.Email);

                        // Ensure tenant is in the return URL path
                        returnUrl = EnsureTenantIdInPath(returnUrl, user.TenantId);
                         _logger.LogInformation("Redirecting newly registered user to: {ReturnUrl}", returnUrl);

                        return LocalRedirect(returnUrl); // Redirect after sign-in
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                     _logger.LogWarning("Error during external login user creation or linking for email {Email}: {ErrorDescription}", Input.Email, error.Description);
                }
            }

            ProviderDisplayName = info.ProviderDisplayName; // Need to set again if ModelState is invalid
            ReturnUrl = returnUrl;
            return Page(); // Show form again if validation failed or user creation failed
        }

        private UserClass CreateUser()
        {
            try
            {
                // Assuming UserClass has a parameterless constructor or can be activated
                return Activator.CreateInstance<UserClass>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(UserClass)}'. " +
                    $"Ensure that '{nameof(UserClass)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the external login page in /Areas/Identity/Pages/Account/ExternalLogin.cshtml");
            }
        }

        // Helper method to ensure TenantId is in the URL path
        // (You might want to move this to a shared service or base class)
        private string EnsureTenantIdInPath(string returnUrl, string tenantId)
        {
            if (string.IsNullOrWhiteSpace(tenantId)) // Cannot add tenant if ID is empty
                 return returnUrl ?? "/";

            var uriBuilder = new UriBuilder(Request.Scheme, Request.Host.Host);
             if (Request.Host.Port.HasValue) uriBuilder.Port = Request.Host.Port.Value;

             var baseUri = uriBuilder.Uri; // Base URL like https://localhost:7160

             var pathAndQuery = returnUrl ?? "/";

             // Handle absolute URLs (though LocalRedirect usually handles relative)
             if (Uri.TryCreate(pathAndQuery, UriKind.Absolute, out var absoluteUri))
             {
                 pathAndQuery = absoluteUri.PathAndQuery; // Use only path and query from absolute URL
                 baseUri = new Uri(absoluteUri.GetLeftPart(UriPartial.Authority)); // Update base URI if needed
             }

            var path = pathAndQuery.Split('?')[0].Trim('/'); // Get path part, remove leading/trailing slashes
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var query = pathAndQuery.Contains('?') ? pathAndQuery.Substring(pathAndQuery.IndexOf('?')) : "";

            // Check if the first segment is already a known tenant
            bool firstSegmentIsTenant = segments.Length > 0 &&
                                        _tenantManager.FindByTenantIdAsync(segments[0]).GetAwaiter().GetResult() != null;

            string newPath;
            if (firstSegmentIsTenant)
            {
                // Replace existing tenant segment
                segments[0] = tenantId;
                 newPath = "/" + string.Join("/", segments);
            }
            else
            {
                 // Prepend tenant segment
                 newPath = "/" + tenantId + (segments.Length > 0 ? "/" + string.Join("/", segments) : "");
            }

            // Ensure minimum path if original was empty/root
             if (string.IsNullOrWhiteSpace(newPath) || newPath == "/") newPath = "/" + tenantId;


            var finalUri = new Uri(baseUri, newPath + query);

             // Return relative path if original returnUrl was relative, otherwise absolute
             if (!Uri.IsWellFormedUriString(returnUrl, UriKind.Absolute) && returnUrl != null) {
                 return finalUri.PathAndQuery; // Return relative path + query
             } else {
                 return finalUri.ToString(); // Return absolute URL
             }
        }
    }
}