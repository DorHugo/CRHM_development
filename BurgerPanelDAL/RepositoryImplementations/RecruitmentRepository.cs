using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class RecruitmentRepository(BurgerPanelDbContext context, UserManager<UserClass> userManager)
    : BaseRepository<Recruitment>(context), IRecruitmentRepository
{
    public Recruitment? ReadRecruitmentWithPanel(string userId)
    {
        var user =  userManager.FindByIdAsync(userId).ConfigureAwait(false).GetAwaiter().GetResult();

        if (user == null)
        {
            return null;
        }
        
        return _context.Recruitments
            .Include(r => r.ExtraQuestions)
            .ThenInclude(qg => qg.Questions)
            .ThenInclude(q => q.Options)
            .Include(r => r.Draws)
            .Include(r => r.Panel)
            .SingleOrDefault(r => r.Draws.Any(d => d.Users.Contains(user)));
    }

    public QuestionGroup ReadDefaultQuestionGroups()
    {
        return _context.Recruitments.Include(r => r.DefaultQuestions).ThenInclude(qg => qg.Questions)
            .ThenInclude(q => q.Options).First().DefaultQuestions.SingleOrDefault();
    }
}