using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class UserRepository(BurgerPanelDbContext context)
{
    /// <summary>
    ///     returns a user with its organization by name
    /// </summary>
    /// <param name="name"></param>
    /// <returns>A single user (nullable)</returns>
    public Task<UserClass?> FindByNameWithOrganizationAsync(string name)
    {
        return context.Users.Include(u => u.Roles).Where(u => u.UserName!.Equals(name) && u.Role == Role.Organisatie)
            .SingleOrDefaultAsync();
    }

    /// <summary>
    ///     A user that is found by its personal code
    /// </summary>
    /// <param name="code"></param>
    /// <returns>A single user (nullable)</returns>
    public async Task<UserClass?> ReadUserByCodeAsync(Code code)
    {
        return await context.Users.Where(c => c.PersonalCode == code.Value).SingleOrDefaultAsync();
    }

    /// <summary>
    ///     returns the panellid role
    /// </summary>
    /// <returns>The panelLidRole</returns>
    public async Task<Roles> ReadRoleByNameAsync()
    {
        return await context.Roles.Where(r => r.Name == "PanelLid").SingleAsync();
    }

    /// <summary>
    ///     Reads all users, from every tenant
    /// </summary>
    /// <returns>An IEnumerable of user</returns>
    public async Task<IEnumerable<UserClass>> ReadAllNonAdminUsersAsync()
    {
        return await context.Users.IgnoreQueryFilters().Include(u => u.Roles).Where(u => u.Roles.Name != "Admin")
            .ToListAsync();
    }
}