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
            .FirstOrDefault(qp => qp.QuestionGroupId.ToString() == questiongroupid && qp.Codes.Any(c => c.SignedUp));
        
        return questionGroup!.Codes.Count;
        
    }

    public int ReadTotalAmountParticapating(string questiongroupid)
    {
        var questionGroup = _context.QuestionGroups
            .Include(q => q.Codes)
            .FirstOrDefault(qp => qp.QuestionGroupId.ToString() == questiongroupid && qp.Codes.Any(c => c.Participating));
        
        return questionGroup!.Codes.Count;
        
    }
    
    public async Task<Code?> ReadCodeByStringCode(string code)
    {
        return await _context.Codes.Where(codeFromDatabase => codeFromDatabase.Value == code).FirstOrDefaultAsync();
    }

    public IEnumerable<Code> ReadCodesFromQuestionGroup(Guid questionGroupId)
    {
        return _context.Codes.Where(c => c.Group.QuestionGroupId == questionGroupId);
    }
}