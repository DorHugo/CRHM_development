using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Organization;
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

        var panelLidRole = new PanelLidRole("1");
        result = await _roleManager.CreateAsync(panelLidRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);

        var organisatieRole = new OrganisatieRole();
        result = await _roleManager.CreateAsync(organisatieRole);
        if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        
        
        #endregion
        
        //User seeding

        #region UserSeeding

        var adminOrganisation = new UserClass
        {
            UserName = "adminOrganisation",
            Email = "adminOrganisation@kdg.com",
            EmailConfirmed = true,
            PersonalCode = ".",
            Roles = organisatieRole
        };
        
        
        result = await _userManager.CreateAsync(adminOrganisation, "Test_123");
        if (result.Succeeded)
        {
            result = await _userManager.AddToRoleAsync(adminOrganisation,
                "Organisatie");
            if (!result.Succeeded) throw new Exception(result.Errors.First().Description);
        }
        else
        {
            throw new Exception(result.Errors.First().Description);
        }
        

        #endregion
    }
}