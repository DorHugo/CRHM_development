using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class UserRepository(BurgerPanelDbContext context)
{
    public Task<UserClass?> CheckCodeExists(string code)
    {
        return context.Users.Include(u => u.Roles)
            .Where(u => u.Roles is PanelLidRole && ((PanelLidRole)u.Roles).UniqueCode == code).SingleOrDefaultAsync();
    }

    public Task<UserClass?> FindByNameWithOrganizationAsync(string name)
    {
        return context.Users.Include(u => u.Roles).Where(u => u.UserName!.Equals(name) && u.Role == Role.Organisatie)
            .FirstAsync()!;
    }

    public Task<UserClass> GetUserByCode(Code code)
    {
        return context.Users.Where(c => c.PersonalCode==code.Value).SingleOrDefaultAsync();
    }
}