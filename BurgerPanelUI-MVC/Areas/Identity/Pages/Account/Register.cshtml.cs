using System.ComponentModel.DataAnnotations;
using System.Text;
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
        var tenants = await _tenantManager.GetAll();

        ExistingTenantIds = tenants.Select(t => t.Id).ToList();


        CurrentTenantId = HttpContext.Session.GetString("CurrentTenantId") ?? "Default";
    }

    [HttpPost]
    public async Task<IActionResult> OnPostAsync(string returnUrl = null)
    {
        _logger.LogInformation("Register POST request received");

        returnUrl ??= Url.Content("~/");
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        ExistingTenantIds = new List<string>();
        var tenantsEnumerator = await _tenantManager.GetAll();

        ExistingTenantIds = tenantsEnumerator.Select(t => t.Id).ToList();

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
                    $@"
<!DOCTYPE html>
<html lang=""nl"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <style>
        body {{
            font-family: Arial, sans-serif;
            background-color: #f4f4f7;
            margin: 0;
            padding: 0;
            -webkit-text-size-adjust: none;
            -ms-text-size-adjust: none;
        }}
        .email-container {{
            max-width: 600px;
            margin: 0 auto;
            background-color: #ffffff;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            overflow: hidden;
        }}
        .preheader {{
            display: none;
            visibility: hidden;
            opacity: 0;
            color: transparent;
            height: 0;
            width: 0;
            font-size: 1px;
            line-height: 1px;
        }}
        .header {{
            background-color: #3869D4;
            color: #ffffff;
            text-align: center;
            padding: 30px 20px;
        }}
        .header h1 {{
            margin: 0;
            font-size: 28px;
            line-height: 1.2;
        }}
        .content {{
            color: #51545E;
            line-height: 1.5;
            font-size: 16px;
            padding: 20px 30px;
        }}
        .content p {{
            margin: 0 0 16px;
        }}
        .button {{
            display: block;
            width: 220px;
            margin: 30px auto;
            text-decoration: none;
            background-color: #3869D4;
            color: #ffffff;
            text-align: center;
            padding: 14px 0;
            border-radius: 6px;
            font-weight: bold;
            font-size: 16px;
        }}
        .button:hover {{
            background-color: #2d57a2;
        }}
        .footer {{
            text-align: center;
            color: #A8AAAF;
            font-size: 12px;
            padding: 20px 30px;
            background-color: #f4f4f7;
        }}
        .footer p {{
            margin: 0;
        }}
        @media only screen and (max-width: 600px) {{
            .email-container {{
                border-radius: 0;
            }}
            .content {{
                padding: 15px 20px;
            }}
            .button {{
                width: 100%;
                margin: 20px 0;
            }}
        }}
    </style>
</head>
<body>
    <div class=""preheader"">
        Bevestig je e-mailadres om je registratie te voltooien.
    </div>

    <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
        <tr>
            <td align=""center"">
                <div class=""email-container"">
                    <!-- Header -->
                    <div class=""header"">
                        <h1>Bevestig je e-mailadres</h1>
                    </div>

                    <!-- Content -->
                    <div class=""content"">
                        <p>Beste gebruiker,</p>
                        <p>
                            Bedankt voor het aanmaken van een account bij ons. Voordat we je account kunnen activeren, willen we graag bevestigen dat dit e-mailadres van jou is.
                        </p>
                        <p>
                            Klik op de knop hieronder om je e-mailadres te bevestigen en je registratie te voltooien:
                        </p>
                        <a href=""{callbackUrl}"" class=""button"">E-mail bevestigen</a>
                        <p>
                            Werkt de knop niet? Kopieer dan de volgende link en plak deze in je browser:
                        </p>
                        <p style=""word-break: break-all; color: #3869D4;"">
                            <a href=""{callbackUrl}"" style=""color: #3869D4; text-decoration: none;"">{callbackUrl}</a>
                        </p>
                        <p>
                            Als je geen account hebt aangemaakt, kun je deze e-mail gerust negeren. Er worden geen verdere stappen ondernomen.
                            Indien u een account hebt aangemaakt als een organisatie, gelieve dan te onthouden dat uw account gelocked blijft tot een administrator je organisatie heeft goedgekeurd.
                        </p>
                        <p>
                            Met vriendelijke groet,<br>
                            Het Team
                        </p>
                    </div>

                    <!-- Footer -->
                    <div class=""footer"">
                        <p>&copy; 2025 samenbeslissen.be. Alle rechten voorbehouden.</p>
                    </div>
                </div>
            </td>
        </tr>
    </table>
</body>
</html>
");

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