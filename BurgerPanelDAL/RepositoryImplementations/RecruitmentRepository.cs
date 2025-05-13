using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class RecruitmentRepository(BurgerPanelDbContext context)
    : BaseRepository<Recruitment>(context), IRecruitmentRepository
{
    public Recruitment? ReadRecruitmentWithPanelByUser(Guid userId)
    {
        return _context.Recruitments
            .Include(r => r.Panel)
            .Include(q => q.DefaultQuestionsGroups).FirstOrDefault(a => a.RecruitmentId == userId);
    }


    public Recruitment ReadRecruitmentWithPanel(Guid id = default)
    {
        return _context.Recruitments.Include(r => r.Panel).Include(r => r.DefaultQuestionsGroups).SingleOrDefault(r => r.RecruitmentId == id) ??
               _context.Recruitments.Include(r => r.Panel).Include(r => r.DefaultQuestionsGroups).First();
    }

    public Recruitment? ReadExtraQuestionFromRecruitmentId(Guid result)
    {
        return _context.Recruitments
            .Include(r => r.ExtraQuestions)
            .ThenInclude(qg => qg.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefault(q => q.RecruitmentId == result);
    }

    public Task<Recruitment?> ReadRecruitmentFromCode(string code)
    {
        var codeClass = _context.Codes.SingleOrDefault(q => q.Value == code);
        return _context.Recruitments
            .AsSplitQuery()
            .Include(r => r.ExtraQuestions)
            .ThenInclude(eq => eq.Questions)
            .ThenInclude(q => q.Options)
            .Include(r => r.Panel)
            .Include(eq => eq.ExtraQuestions).ThenInclude(q => q.Questions).ThenInclude(o => o.Options)
            .Include(r => r.DefaultQuestionsGroups.Where(q => q.Codes.Contains(codeClass)))
            .ThenInclude(qg => qg.Codes)
            .Where(r => r.DefaultQuestionsGroups
                .SelectMany(qg => qg.Codes)
                .Any(c => c.Value == code)
            )
            .SingleOrDefaultAsync();
    }

    public IEnumerable<QuestionGroup> ReadQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return _context.QuestionGroups
            .Where(qg => qg.RecruitmentId == recruitmentId)
            .Where(q => q.isLotingGroup)
            .ToList();
    }

    public Recruitment? ReadRecruitmentFromPanelIdWithCodes(Guid panelId)
    {
        var recruitment = _context.Recruitments.Include(r => r.DefaultQuestionsGroups)
            .ThenInclude(c => c.Codes)
            .Include(r => r.ExtraQuestions)
            .ThenInclude(q => q.Questions)
            .ThenInclude(q => q.Options)
            .Include(r => r.Panel)
            .SingleOrDefault(p => p.Panel.PanelId == panelId);

        if (recruitment != null)
            recruitment.DefaultQuestionsGroups = recruitment.DefaultQuestionsGroups.Where(r => r.isLotingGroup).ToList();

        return recruitment;
    }

    public Recruitment? ReadRecruitmentWithPanelAndParticipants(Guid recruitmentId)
    {
        return _context.Recruitments
            .Include(p => p.Panel)
            .ThenInclude(q => q.Participants)
            .ThenInclude(u => u.User)
            .SingleOrDefault(a => a.RecruitmentId == recruitmentId);
    }

    public Recruitment ReadRecruitmentWithQuestionGroups(Guid recruitmentId)
    {
        return _context.Recruitments
                .Include(r => r.DefaultQuestionsGroups.Where(qg => qg.isLotingGroup))
                .ThenInclude(qg => qg.Codes)
                .SingleOrDefault(qg => qg.RecruitmentId == recruitmentId);
    }

    public Recruitment ReadPanelFromRecruitmentId(Guid recruitmentGuid)
    {
        return context.Recruitments.Include(p => p.Panel).ThenInclude(pp => pp.Participants)
            .SingleOrDefault(p => p.RecruitmentId == recruitmentGuid);
    }
}