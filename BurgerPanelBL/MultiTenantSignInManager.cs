using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace BurgerPanelBL;

public class MultiTenantSignInManager(
    UserManager<UserClass> userManager,
    IHttpContextAccessor contextAccessor,
    ITenantContext tenantContext) 
    : SignInManager<UserClass>(userManager, contextAccessor, null, null, null, null, null)
{
    public override async Task<SignInResult> PasswordSignInAsync(
        string userName, string password, bool isPersistent, bool lockoutOnFailure)
    {
        var user = await UserManager.FindByNameAsync(userName);
        if (user?.TenantId != tenantContext.OrganizationClass.TenantId)
            return SignInResult.Failed;
        
        return await base.PasswordSignInAsync(userName, password, isPersistent, lockoutOnFailure);
    }
}