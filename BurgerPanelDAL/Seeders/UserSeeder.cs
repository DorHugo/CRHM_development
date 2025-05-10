using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace BurgerPanelDAL.Seeders;

public class UserSeeder
{
    private readonly RoleManager<Roles> _roleManager;
    private readonly UserManager<UserClass> _userManager;

    public UserSeeder(UserManager<UserClass> userManager, RoleManager<Roles> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync(IConfiguration config)
    {
        #region RoleSeeding

        var adminRole = new AdminRole();
        var result = await _roleManager.CreateAsync(adminRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var burgerRole = new BurgerRole();
        result = await _roleManager.CreateAsync(burgerRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var panelLidRole = new PanelLidRole();
        result = await _roleManager.CreateAsync(panelLidRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var organisatieRole = new OrganisatieRole();
        result = await _roleManager.CreateAsync(organisatieRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        #endregion

        //User seeding

        #region UserSeeding

        var tenantId = config["AvailableTenants:Tenants:0:Id"] ?? throw new ArgumentNullException("TenantId is null");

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

        result = await _userManager.CreateAsync(panelLid, "Test_123!");
        if (result.Succeeded)
        {
            result = await _userManager.AddToRoleAsync(panelLid,
                "Organisatie");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }

        result = await _userManager.CreateAsync(superAdmin, "Test_123!");
        if (result.Succeeded)
        {
            result = await _userManager.AddToRoleAsync(superAdmin, "Admin");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }

        #endregion
    }
}