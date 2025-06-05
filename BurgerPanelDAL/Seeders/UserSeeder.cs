using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelDAL.Seeders;

public class UserSeeder(UserManager<UserClass> userManager, RoleManager<Roles> roleManager,BurgerPanelDbContext context)
{
    public async Task SeedAsync(IConfiguration config)
    {
        #region RoleSeeding

        var adminRole = new AdminRole();
        var result = await roleManager.CreateAsync(adminRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var burgerRole = new BurgerRole();
        result = await roleManager.CreateAsync(burgerRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var panelLidRole = new PanelLidRole();
        result = await roleManager.CreateAsync(panelLidRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var organisatieRole = new OrganisatieRole();
        result = await roleManager.CreateAsync(organisatieRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        #endregion

        //User seeding

        #region UserSeeding

        var tenantId = config["AvailableTenants:Tenants:0:Id"] ?? throw new ArgumentNullException(nameof(config));

        var panelLid = new UserClass
        {
            UserName = "Test@gmail.com",
            Email = "Test@gmail.com",
            EmailConfirmed = true,
            PersonalCode = "123456",
            Roles = organisatieRole,
            TenantId = tenantId
        };

        var superAdmin = new UserClass
        {
            UserName = "burgerpanelplatforminfo@gmail.com",
            Email = "burgerpanelplatforminfo@gmail.com",
            EmailConfirmed = true,
            Roles = adminRole,
            TenantId = tenantId,
            Role = Role.Admin
        };

        result = await userManager.CreateAsync(panelLid, "Test_123!");
        if (result.Succeeded)
        {
            result = await userManager.AddToRoleAsync(panelLid,
                "Organisatie");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }

        result = await userManager.CreateAsync(superAdmin, "Test_123!");
        if (result.Succeeded)
        {
            result = await userManager.AddToRoleAsync(superAdmin, "Admin");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }

        #endregion
        
        #region OrganizationUsersWithRealNames

        Tenant gemeenteAmsterdamTenant = new Tenant("Gemeente Mortsel", "Gemeente Mortsel");
        context.Tenants.Add(gemeenteAmsterdamTenant);
        
        var amsterdamUser = new UserClass
        {
            UserName = "j.vandermeer@mortsel.be",
            Email = "j.vandermeer@mortsel.be",
            EmailConfirmed = true,
            Roles = organisatieRole,
            Role = Role.Organisatie,
            TenantId = gemeenteAmsterdamTenant.Id,
        };

        var rotterdamUser = new UserClass
        {
            UserName = "j.vandermer@mortsel.be",
            Email = "j.vandermer@mortsel.be",
            EmailConfirmed = true,
            Roles = organisatieRole,
            Role = Role.Organisatie,
            TenantId = gemeenteAmsterdamTenant.Id,
        };

        result = await userManager.CreateAsync(amsterdamUser, "Gemeente123!");
        if (result.Succeeded)
        {
            result = await userManager.AddToRoleAsync(amsterdamUser, "Organisatie");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }

        result = await userManager.CreateAsync(rotterdamUser, "Gemeente456!");
        if (result.Succeeded)
        {
            result = await userManager.AddToRoleAsync(rotterdamUser, "Organisatie");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }

        #endregion

    }
}