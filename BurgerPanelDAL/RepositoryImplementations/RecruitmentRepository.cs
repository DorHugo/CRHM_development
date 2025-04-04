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
    public Recruitment? ReadRecruitmentWithPanel(Guid userId)
    {
        return _context.Recruitments
            .Include(r => r.Panel)
            .Include(q => q.DefaultQuestions)
            .Where(a => a.RecruitmentId == userId).FirstOrDefault();
    }

    public QuestionGroup ReadDefaultQuestionGroups()
    {
        return _context.Recruitments.Include(r => r.DefaultQuestions).ThenInclude(qg => qg.Questions)
            .ThenInclude(q => q.Options)
            .First()
            .DefaultQuestions
            .Where(a => !(a.isLotingGroup) && !(a.isExtraQuestions))
            .FirstOrDefault();
    }

    public Recruitment ReadRecruitment()
    {
        return _context.Recruitments.FirstOrDefault()!;
        return _context.Recruitments.FirstOrDefault();
    }

    public Recruitment? ReadExtraQuestionFromRecruitmentId(Guid result)
    {
        return _context.Recruitments
            .Include(r => r.ExtraQuestions)
            .ThenInclude(qg => qg.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefault(q => q.RecruitmentId == result);
    }

    public Recruitment ReadRecruitmentFromCode(string code)
    {
        return _context.Recruitments.Include(p=>p.Panel)
            .FirstOrDefault(r => r.DefaultQuestions
                .Any(qg => qg.Codes
                    .Any(c => c.Value == code)))!;
        return await _context.Recruitments
            .AsSplitQuery()
            .Include(r => r.ExtraQuestions)
            .ThenInclude(eq => eq.Questions)
            .ThenInclude(q => q.Options)
            .Include(r => r.Panel)
            .Include(r => r.DefaultQuestions)
            .ThenInclude(qg => qg.Codes)
            .Where(r => r.DefaultQuestions
                .SelectMany(qg => qg.Codes)
                .Any(c => c.Value == code)
            )
            .AsNoTracking()
            .OrderBy(r => r.RecruitmentId)
            .FirstOrDefaultAsync();
    }
    
    public IEnumerable<QuestionGroup> ReadQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return _context.QuestionGroups
            .Where(qg => qg.RecruitmentId == recruitmentId)
            .Where(q => q.isLotingGroup)
            .ToList();
    }

    public Recruitment ReadPanelFromRecruitmentId(Guid recruitmentGuid)
    {
        return context.Recruitments.Include (p => p.Panel).ThenInclude(pp => pp.Participants).SingleOrDefault(p => p.RecruitmentId == recruitmentGuid);
    }
}