using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class QuestionGroupRepository : BaseRepository<QuestionGroup>, IQuestionGroupRepository
{
    public QuestionGroupRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public IEnumerable<QuestionGroup> ReadQuestionGroupsByRecruitmentId(Guid recruitmentId)
    {
        return _context.QuestionGroups.Where(Qg => Qg.RecruitmentId == recruitmentId).Include(c => c.Codes).Where(q => q.isLotingGroup)
            .ToList();
    }

    public QuestionGroup ReadQuestionGroupsByCode(string code)
    {
        return _context.QuestionGroups.Where(Qg => Qg.Codes.Any(c => c.Value == code)).FirstOrDefault();
    }

    public QuestionGroup ReadExtraQuestionFromRecruitmentId(Guid result)
    {
        return _context.QuestionGroups.Include(q => q.Questions)
            .ThenInclude(o => o.Options).FirstOrDefault(q => q.RecruitmentId == result && q.isExtraQuestions)!;
    }
    
    public IEnumerable<Code> ReadAllQuestionGroupsWithCodes(string codes)
    {
        return _context.Codes;
    }

    public IEnumerable<QuestionGroup> ReadAllQuestionGroupsWithQuestionAndOptions(string codes)
    {
        return _context.QuestionGroups.Include(q => q.Questions).ThenInclude(o => o.Options).ToList();
    }
}