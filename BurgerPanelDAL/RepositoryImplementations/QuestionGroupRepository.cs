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
        return _context.QuestionGroups.Where(Qg => Qg.RecruitmentId == recruitmentId).ToList();
    }

    public QuestionGroup ReadQuestionGroupsByCode(string code)
    {
        return _context.QuestionGroups.Where(Qg => Qg.Codes.Any(c => c.Value == code)).FirstOrDefault();
    }
}