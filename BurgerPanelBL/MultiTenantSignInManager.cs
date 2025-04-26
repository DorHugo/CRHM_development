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
    public override Task<SignInResult> PasswordSignInAsync(UserClass user, string password, bool isPersistent,
        bool lockoutOnFailure)
    {
        if (user.TenantId != tenant.Id)
        {
            return Task.FromResult(SignInResult.Failed);
        }

        return base.PasswordSignInAsync(user, password, isPersistent, lockoutOnFailure);
    }
};