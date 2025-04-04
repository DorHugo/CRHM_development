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
            .Include(q => q.Codes).FirstOrDefault(Qp => Qp.QuestionGroupId.ToString() == to);
        return questionGroup!.Codes.Count;
    }

    public int ReadTotalAmountLogedIn(string questiongroupid)
    {
        var questionGroup = _context.QuestionGroups
            .Include(q => q.Codes)
            .FirstOrDefault(qp => qp.QuestionGroupId.ToString() == questiongroupid && qp.Codes.Any(c => c.SignenUp));
        
        return questionGroup!.Codes.Count;
        
    }

    public int ReadTotalAmountParticapating(string questiongroupid)
    {
        var questionGroup = _context.QuestionGroups
            .Include(q => q.Codes)
            .FirstOrDefault(qp => qp.QuestionGroupId.ToString() == questiongroupid && qp.Codes.Any(c => c.Participating));
        
        return questionGroup!.Codes.Count;
        
    }
 
}