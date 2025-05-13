using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class ApplicationUserStore(BurgerPanelDbContext context, Tenant tenant, IdentityErrorDescriber? describer = null)
    : UserStore<UserClass>(context, describer)
{
    public override Task<IdentityResult> CreateAsync(UserClass user,
        CancellationToken cancellationToken = new CancellationToken())
    {
        if (string.IsNullOrEmpty(user.TenantId))
        {
            user.TenantId = tenant?.Id ?? throw new InvalidOperationException("No tenant ID available");
        }
        return base.CreateAsync(user, cancellationToken);
    }
}