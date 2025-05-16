using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class CodeRepository(BurgerPanelDbContext context) : BaseRepository<Code>(context), ICodeRepository
{
    /// <summary>
    ///     Returns the code object according too the code given in the parameter. Can be null.
    /// </summary>
    /// <param name="code"></param>
    /// <returns>Code</returns>
    public async Task<Code?> ReadCodeByStringCode(string code)
    {
        return await Context.Codes.Where(codeFromDatabase => codeFromDatabase.Value == code).SingleOrDefaultAsync();
    }

    /// <summary>
    ///     Returns all the codes from a questiongroup
    /// </summary>
    /// <param name="questionGroupId"></param>
    /// <returns>List of codes from questiongroup</returns>
    public IEnumerable<Code> ReadCodesFromQuestionGroup(Guid questionGroupId)
    {
        return Context.Codes.Where(c => c.Group.QuestionGroupId == questionGroupId);
    }
}