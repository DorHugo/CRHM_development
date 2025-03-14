using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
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


    public Recruitment ReadRecruitmentWithPanel(string userId)
    {
        var recruitment = _context.Recruitments.Include(r => r.Panel)
            .Include(d => d.DefaultQuestions)
            .ThenInclude(qp => qp.Questions)
            .ThenInclude(OP => OP.Options)
            .Include(r => r.Draws)
            .Where(r => r.Draws.Any(d => d.Users.Any(u => u.Id == userId)))
            .FirstOrDefault();
        return recruitment;
    }

    public QuestionGroup ReadDefaultQuestions()
    {
        var defaultQuestions = _context.QuestionGroups
            .Include(d => d.Questions)
            .ThenInclude(q => q.Options).FirstOrDefault();
        return defaultQuestions;
    }
}