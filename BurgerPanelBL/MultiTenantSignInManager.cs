using System.Security.Claims;
using BurgerPanelDomain;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BurgerPanelBL;

public class MultiTenantSigninManager(
    UserManager<UserClass> userManager,
    IHttpContextAccessor contextAccessor,
    IUserClaimsPrincipalFactory<UserClass> claimsFactory,
    IOptions<IdentityOptions> optionsAccessor,
    ILogger<SignInManager<UserClass>> logger,
    IAuthenticationSchemeProvider schemes,
    IUserConfirmation<UserClass> confirmation,
    Tenant tenant
)
    : SignInManager<UserClass>(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes,
        confirmation)
{
    private Tenant _tenant = tenant;
    /*public override Task<SignInResult> PasswordSignInAsync(UserClass user, string password, bool isPersistent,
        bool lockoutOnFailure)
    {
        if (user.TenantId != tenant.Id)
        {
            return Task.FromResult(SignInResult.Failed);
        }

        return base.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure);
    }*/

    public override async Task<SignInResult> PasswordSignInAsync(string userName, string password, bool isPersistent,
        bool lockoutOnFailure)
    {
        var user = await userManager.FindByEmailAsync(userName);
        if (user == null) return SignInResult.Failed;

        if (!user.IsActive) return SignInResult.NotAllowed;

        var result = await base.PasswordSignInAsync(userName, password, isPersistent, lockoutOnFailure);

        if (result.Succeeded)
            if (!string.IsNullOrEmpty(user.TenantId))
                _tenant = new Tenant(user.TenantId, user.TenantId);

        return result;
    }

    public override async Task<ClaimsPrincipal> CreateUserPrincipalAsync(UserClass user)
    {
        var principal = await base.CreateUserPrincipalAsync(user);

        if (principal.Identity is ClaimsIdentity identity)
        {
            if (user.Role != null &&
                !identity.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == user.Role.ToString()))
                identity.AddClaim(new Claim(ClaimTypes.Role, user.Role.ToString()));

            if (!string.IsNullOrEmpty(user.TenantId) &&
                !identity.HasClaim(c => c.Type == "TenantId" && c.Value == user.TenantId))
                identity.AddClaim(new Claim("TenantId", user.TenantId));

            if (user.Roles != null)
            {
                var roleName = user.Roles.Name;
                if (!string.IsNullOrEmpty(roleName) &&
                    !identity.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == roleName))
                    identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
            }
        }

        return principal;
    }
};