using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class UserRepository(BurgerPanelDbContext context)
{
    public Task<UserClass?> CheckCodeExists(string code)
    {
        return context.Users.Include(u => u.Roles)
            .Where(u => u.Roles is PanelLidRole && ((PanelLidRole)u.Roles).UniqueCode == code).FirstOrDefaultAsync();
    }
}