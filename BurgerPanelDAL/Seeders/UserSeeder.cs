using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;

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

    public async Task SeedAsync()
    {
        #region RoleSeeding

        var adminRole = new AdminRole();
        var result = await _roleManager.CreateAsync(adminRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var burgerRole = new BurgerRole();
        result = await _roleManager.CreateAsync(burgerRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var panelLidRole = new PanelLidRole("Test56");
        result = await _roleManager.CreateAsync(panelLidRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var organisatieRole = new OrganisatieRole();
        result = await _roleManager.CreateAsync(organisatieRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        
        
        #endregion


        //User seeding

        #region UserSeeding

        var panelLid = new UserClass
        {
            UserName = "Jef",
            Email = "jefTestMail123@gmail.com",
            EmailConfirmed = true,
            PersonalCode = "aaaaaa",
            Roles = panelLidRole
        };

        result = await _userManager.CreateAsync(panelLid, "Test_123");
        if (result.Succeeded)
        {
            result = await _userManager.AddToRoleAsync(panelLid,
                "PanelLid");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }
        

        #endregion
    }
}