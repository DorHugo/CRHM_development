using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class RecruitmentRepository(BurgerPanelDbContext context)
    : BaseRepository<Recruitment>(context), IRecruitmentRepository
{
    /// <summary>
    ///     returns the recruitment that a user is in together with the recruitment's panel
    /// </summary>
    /// <param name="userId"></param>
    /// <returns>A Recruitment (nullable)</returns>
    public async Task<Recruitment?> ReadRecruitmentWithPanelByUserAsync(Guid userId)
    {
        return await Context.Recruitments
            .Include(r => r.Panel)
            .Include(q => q.DefaultQuestionsGroups).FirstOrDefaultAsync(a => a.RecruitmentId == userId);
    }

    /// <summary>
    ///     returns the recruitment with its panel
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A recruitment</returns>
    public Recruitment ReadRecruitmentWithPanel(Guid id = default)
    {
        return Context.Recruitments.Include(r => r.Panel).Include(r => r.DefaultQuestionsGroups)
                   .SingleOrDefault(r => r.RecruitmentId == id) ??
               Context.Recruitments.Include(r => r.Panel).Include(r => r.DefaultQuestionsGroups).First();
    }

    /// <summary>
    ///     returns the recruitment with extra questions and their options
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public async Task<Recruitment?> ReadExtraQuestionFromRecruitmentIdAsync(Guid recruitmentId)
    {
        return await Context.Recruitments
            .Include(r => r.ExtraQuestions)
            .ThenInclude(qg => qg!.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(q => q.RecruitmentId == recruitmentId);
    }

    /// <summary>
    ///     returns a recruitment with its extra questions, options, panel, defaultQuestionGroup and codes
    /// </summary>
    /// <param name="code"></param>
    /// <returns>A recruitment (nullable)</returns>
    public Task<Recruitment?> ReadRecruitmentFromCodeAsync(string code)
    {
        var codeClass = Context.Codes.SingleOrDefault(q => q.Value == code);
        if (codeClass == null) return Task.FromResult<Recruitment?>(null);
        return Context.Recruitments
            .AsSplitQuery()
            .Include(r => r.ExtraQuestions)
            .ThenInclude(eq => eq!.Questions)
            .ThenInclude(q => q.Options)
            .Include(r => r.Panel)
            .Include(eq => eq.ExtraQuestions).ThenInclude(q => q!.Questions).ThenInclude(o => o.Options)
            .Include(r => r.DefaultQuestionsGroups.Where(q => q.Codes.Contains(codeClass)))
            .ThenInclude(qg => qg.Codes)
            .Where(r => r.DefaultQuestionsGroups
                .SelectMany(qg => qg.Codes)
                .Any(c => c.Value == code)
            )
            .SingleOrDefaultAsync();
    }

    /// <summary>
    ///     Reads the questionGroups of a recruitment that are also lotingGroups
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>An IEnumerable of QuestionGroup</returns>
    public async Task<IEnumerable<QuestionGroup>> ReadQuestionGroupsByRecruitmentIdAsync(Guid recruitmentId)
    {
        return await Context.QuestionGroups
            .Where(qg => qg.RecruitmentId == recruitmentId)
            .Where(q => q.isLotingGroup)
            .ToListAsync();
    }

    /// <summary>
    ///     returns recruitment with codes, extra questions and panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A single recruitment</returns>
    public async Task<Recruitment?> ReadRecruitmentFromPanelIdWithCodes(Guid panelId)
    {
        var recruitment = await Context.Recruitments.AsNoTracking().Include(r => r.DefaultQuestionsGroups)
            .ThenInclude(c => c.Codes)
            .Include(r => r.ExtraQuestions)
            .ThenInclude(q => q!.Questions)
            .ThenInclude(q => q.Options)
            .Include(r => r.Panel)
            .SingleOrDefaultAsync(p => p.Panel != null && p.Panel.PanelId == panelId);

        if (recruitment != null)
            recruitment.DefaultQuestionsGroups =
                recruitment.DefaultQuestionsGroups.Where(r => r.isLotingGroup).ToList();

        return recruitment;
    }

    /// <summary>
    ///     returns the recruitment with its panel and the participants of that panel
    /// </summary>
    /// <param name="recruitmentId"></param>
    /// <returns>A recruitment (nullable)</returns>
    public async Task<Recruitment?> ReadRecruitmentWithPanelAndParticipants(Guid recruitmentId)
    {
        return await Context.Recruitments
            .Include(p => p.Panel)
            .ThenInclude(q => q!.Participants)
            .ThenInclude(u => u.User)
            .SingleOrDefaultAsync(a => a.RecruitmentId == recruitmentId);
    }

    /// <summary>
    ///     returns a recruitment with its default questionGroups
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns>A single recruitment (nullable)</returns>
    public async Task<Recruitment?> ReadRecruitmentWithQuestionGroupsFromPanelId(Guid panelId)
    {
        return await Context.Recruitments
            .Include(r => r.DefaultQuestionsGroups.Where(qg => qg.isLotingGroup))       
            .ThenInclude(qg => qg.Codes)
            .Include(e => e.ExtraQuestions)
            .ThenInclude(q => q!.Questions)
            .ThenInclude(q => q.Options)
            .Include(p => p.Panel)
            .FirstOrDefaultAsync(qg => qg.Panel.PanelId == panelId);
    }

    /// <summary>
    ///     returns the panel with its participants from a recruitment
    /// </summary>
    /// <param name="recruitmentGuid"></param>
    /// <returns>A single recruitment (nullable)</returns>
    public async Task<Recruitment?> ReadPanelFromRecruitmentId(Guid recruitmentGuid)
    {
        return await Context.Recruitments.Include(p => p.Panel).ThenInclude(pp => pp!.Participants)
            .SingleOrDefaultAsync(p => p.RecruitmentId == recruitmentGuid);
    }
}