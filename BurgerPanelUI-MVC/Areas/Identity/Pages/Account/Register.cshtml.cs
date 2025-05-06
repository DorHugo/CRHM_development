#nullable disable

using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using BurgerPanelBL;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDomain;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace BurgerPanelUI_MVC.Areas.Identity.Pages.Account;

#nullable enable
[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly IEmailSender _emailSender;
    private readonly IUserEmailStore<UserClass> _emailStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IOrganizationManager _organizationManager;
    private readonly RoleManager<Roles> _roleManager;
    private readonly MultiTenantSigninManager _signInManager;
    private readonly TenantContext _tenantContext;
    private readonly ITenantManager _tenantManager;
    private readonly UserManager<UserClass> _userManager;
    private readonly IUserStore<UserClass> _userStore;

    public RegisterModel(
        UserManager<UserClass> userManager,
        IUserStore<UserClass> userStore,
        MultiTenantSigninManager signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        IOrganizationManager organizationManager,
        RoleManager<Roles> roleManager,
        TenantContext tenantContext, ITenantManager tenantManager)
    {
        _userManager = userManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _organizationManager = organizationManager;
        _roleManager = roleManager;
        _tenantContext = tenantContext;
        _tenantManager = tenantManager;
    }

    public string CurrentTenantId { get; set; }

    [BindProperty] public InputModel Input { get; set; }

    public string ReturnUrl { get; set; }

    public IList<AuthenticationScheme> ExternalLogins { get; set; }

    public List<string> ExistingTenantIds { get; set; }

    public async Task OnGetAsync(string returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        ExistingTenantIds = new List<string>();
        var tenants = _tenantManager.GetAllAsync().GetAsyncEnumerator();
        while (tenants.MoveNextAsync().GetAwaiter().GetResult()) ExistingTenantIds.Add(tenants.Current.Id);

        CurrentTenantId = HttpContext.Session.GetString("CurrentTenantId") ?? "Default";
    }

    [HttpPost]
    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        _logger.LogInformation("Register POST request received");

        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        ExistingTenantIds = new List<string>();
        var tenantsEnumerator = _tenantManager.GetAllAsync().GetAsyncEnumerator();
        while (tenantsEnumerator.MoveNextAsync().GetAwaiter().GetResult())
            ExistingTenantIds.Add(tenantsEnumerator.Current.Id);

        var currentTenantId = HttpContext.Session.GetString("CurrentTenantId") ?? "Default";
        _logger.LogInformation($"Registering user with tenant ID: {currentTenantId}");

        if (ModelState.IsValid)
        {
            if (Input.UserType == "Organization" && string.IsNullOrEmpty(Input.OrganizationName))
            {
                ModelState.AddModelError(string.Empty, "Organization Name is required when selecting Organization.");
                return Page();
            }

            if (Input.UserType == "Organization" && ExistingTenantIds.Any(t =>
                    t.Equals(Input.OrganizationName, StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(string.Empty,
                    "This organization name is already registered. Please choose a different name.");
                return Page();
            }

            var user = CreateUser();
            //TODO remove this in deployment so that the user can confirm their email account
            user.EmailConfirmed = true;
            user.IsActive = Input.UserType == "Public";

            if (Input.UserType == "Organization")
                user.TenantId = Input.OrganizationName;
            else
                user.TenantId = currentTenantId;

            _logger.LogInformation($"Creating user with tenant ID: {user.TenantId}");

            user.Role = Input.UserType == "Organization" ? Role.Organisatie : Role.Burger;
            user.Roles = await _roleManager.FindByNameAsync("Organisatie") ??
                         throw new Exception("Organization role could not be found in the database!");

            await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("User created a new account with password.");

                if (Input.UserType == "Organization")
                {
                    var organization = await _organizationManager.AddAsync(o =>
                    {
                        o.Name = Input.OrganizationName;
                        o.ContactPersoon = user;
                        o.TenantId = user.TenantId;
                        o.IsActive = false;
                        o.OrganizationUsers = new List<OrganizationUser>
                        {
                            new()
                            {
                                User = user,
                                TenantId = user.TenantId
                            }
                        };
                    });

                    user.Organization = new OrganizationUser
                        { Organization = organization, User = user, TenantId = user.TenantId };
                    await _userManager.UpdateAsync(user);
                    await _tenantManager.AddAsync(t =>
                    {
                        t.Id = organization.Name;
                        t.Name = organization.Name;
                    });
                }

                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    null,
                    new { area = "Identity", userId, code, returnUrl },
                    Request.Scheme);

                await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl });

                if (user.IsActive)
                {
                    await _signInManager.SignInAsync(user, false);

                    HttpContext.Session.SetString("CurrentTenantId", user.TenantId);

                    var matchingTenant = await _tenantManager.FindByTenantIdAsync(user.TenantId);

                    if (matchingTenant != null) _tenantContext.Tenant = matchingTenant;

                    returnUrl = EnsureTenantIdInPath(returnUrl, user.TenantId);
                }
                else
                {
                    return RedirectToPage("RegisterAwaitingApproval");
                }

                returnUrl = $"/{user.TenantId}";
                return LocalRedirect(returnUrl);
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
        }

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

            if (segments.Length == 0 || string.IsNullOrEmpty(segments[0]))
                return new Uri(uri, $"/{tenantId}/").ToString();

            var existingTenantInPath = _tenantManager.FindByTenantIdAsync(tenantId).GetAwaiter().GetResult() != null;
            if (existingTenantInPath)
                segments[0] = tenantId;
            else
                segments = new[] { tenantId }.Concat(segments).ToArray();

            var newPath = $"/{string.Join("/", segments)}";
            return new Uri(uri, newPath).ToString();
        }

        if (string.IsNullOrWhiteSpace(path)) return $"/{tenantId}";

        var existingTenant = _tenantManager.FindByTenantIdAsync(tenantId).GetAwaiter().GetResult() != null;

        if (existingTenant)
            segments[0] = tenantId;
        else
            segments = new[] { tenantId }.Concat(segments).ToArray();

        return $"/{string.Join("/", segments)}";
    }

    private UserClass CreateUser()
    {
        try
        {
            return Activator.CreateInstance<UserClass>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(UserClass)}'. " +
                                                $"Ensure that '{nameof(UserClass)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                                                $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
        }
    }

    private IUserEmailStore<UserClass> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
            throw new NotSupportedException("The default UI requires a user store with email support.");

        return (IUserEmailStore<UserClass>)_userStore;
    }

    public class InputModel
    {
        [Required]
        [Display(Name = "User Type")]
        public string UserType { get; set; }

        [Display(Name = "Organization Name")] public string? OrganizationName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.",
            MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
}