using BurgerPanelDAL.DBContext_package;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class UserRepository(BurgerPanelDbContext context)
{


    public Task<UserClass?> FindByNameWithOrganizationAsync(string name)
    {
        return context.Users.Include(u => u.Roles).Where(u => u.UserName!.Equals(name) && u.Role == Role.Organisatie)
            .FirstAsync()!;
    }

    public Task<UserClass> GetUserByCode(Code code)
    {
        return context.Users.Where(c => c.PersonalCode==code.Value).SingleOrDefaultAsync();
    }

    public Task<Roles> ReadRoleByNameAsync(string panellid)
    {
        return context.Roles.Where(r => r.Name == panellid).SingleOrDefaultAsync();
    }
    
    public UserClass? ReadUserById(string userId)
    {
        return context.Users.SingleOrDefault(u => u.Id == userId);
    }
}