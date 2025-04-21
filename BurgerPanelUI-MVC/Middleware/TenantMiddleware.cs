using System.Security.Claims;
using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelUI_MVC.Middleware;

public class TenantMiddleware(ITenantContext tenantContext, BurgerPanelDbContext dbContext) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var tenantId = context.User.FindFirstValue("TenantId");
        
        if (string.IsNullOrEmpty(tenantId))
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("Tenant niet gespecificeerd.");
            return;
        }

        var organizationExists = await dbContext.Organizations
            .AnyAsync(o => o.TenantId == tenantId);
        
        if (!organizationExists)
        {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("Ongeldige tenant.");
            return;
        }
        
        tenantContext.OrganizationClass.TenantId = tenantId;
        await next(context);
    }
}