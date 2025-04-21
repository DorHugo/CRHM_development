using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BurgerPanelBL;

public class ApplicationUserStore(
    BurgerPanelDbContext context,
    ITenantContext tenantContext) 
    : UserStore<UserClass>(context)
{
    public override Task<IdentityResult> CreateAsync(UserClass user, CancellationToken cancellationToken = default)
    {
        user.TenantId = tenantContext.OrganizationClass.TenantId; 
        return base.CreateAsync(user, cancellationToken);
    }
}