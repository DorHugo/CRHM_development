using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class RecruitmentRepository(BurgerPanelDbContext context)
    : BaseRepository<Recruitment>(context), IRecruitmentRepository
{
    public Recruitment? ReadRecruitmentWithPanel(Guid userId)
    {
        return _context.Recruitments
            .Include(r => r.Panel)
            .Include(q => q.DefaultQuestions).FirstOrDefault(a => a.RecruitmentId == userId);
    }

    public QuestionGroup ReadDefaultQuestionGroups()
    {
        return _context.Recruitments.Include(r => r.DefaultQuestions).ThenInclude(qg => qg.Questions)
            .ThenInclude(q => q.Options)
            .First()
            .DefaultQuestions
            .FirstOrDefault(a => a is { isLotingGroup: false, isExtraQuestions: false })!;
    }

    public Recruitment ReadRecruitment()
    {
        return _context.Recruitments.FirstOrDefault()!;
    }

    public Recruitment ReadRecruitmentFromCode(string code)
    {
        return _context.Recruitments.Include(p=>p.Panel)
            .FirstOrDefault(r => r.DefaultQuestions
                .Any(qg => qg.Codes
                    .Any(c => c.Value == code)))!;
    }
    
    public IEnumerable<QuestionGroup> ReadQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return _context.QuestionGroups
            .Where(qg => qg.RecruitmentId == recruitmentId)
            .Where(q => q.isLotingGroup)
            .ToList();
    }
}