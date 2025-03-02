using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL;

public class UserRepository
{
    private readonly BurgerPanelDbContext _context;

    public UserRepository(BurgerPanelDbContext context)
    {
        _context = context;
    }

    public Task<UserClass?> CheckCodeExists(string code)
    {
        return _context.Users.Include(u => u.Roles)
            .Where(u => u.Roles is PanelLidRole && ((PanelLidRole)u.Roles).UniqueCode == code).FirstOrDefaultAsync();
    }
}