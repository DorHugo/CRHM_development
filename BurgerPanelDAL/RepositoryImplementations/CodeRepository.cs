using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class CodeRepository : BaseRepository<Code>, ICodeRepository
{
    public CodeRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public int ReadTotalAmountRecruited(string to)
    {
        var questionGroup = _context.QuestionGroups
            .Include(q => q.Codes)
            .Where(Qp => Qp.QuestionGroupId.ToString() == to).FirstOrDefault();
        return questionGroup.Codes.Count;
    }

    public int ReadTotalAmountLogedIn(string questiongroupid)
    {
        var questionGroup = _context.QuestionGroups
            .Include(q => q.Codes)
            .Where(Qp => Qp.QuestionGroupId.ToString() == questiongroupid && Qp.Codes.Any(c => c.SignenUp))
            .FirstOrDefault();
        
        return questionGroup.Codes.Count;
        
    }

    public int ReadTotalAmountParticapating(string questiongroupid)
    {
        var questionGroup = _context.QuestionGroups
            .Include(q => q.Codes)
            .Where(Qp => Qp.QuestionGroupId.ToString() == questiongroupid && Qp.Codes.Any(c => c.Participating))
            .FirstOrDefault();
        
        return questionGroup.Codes.Count;
        
    }
 
}