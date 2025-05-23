using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class CodeManager(ICodeRepository repository) : BaseManager<Code, ICodeRepository>(repository), ICodeManager
{
    /// <summary>
    ///     Returns a code object that has the code given in the parameter
    /// </summary>
    /// <param name="code"></param>
    /// <returns>Code</returns>
    public Task<Code?> GetCodeByCodeString(string code)
    {
        return Repository.ReadCodeByStringCode(code);
    }

    /// <summary>
    ///     Returns a list of codes from a questiongroup
    /// </summary>
    /// <param name="questionGroupId"></param>
    /// <returns>A list of codes from a questiongroup</returns>
    public IEnumerable<Code> GetCodesFromQuestionGroup(Guid questionGroupId)
    {
        return Repository.ReadCodesFromQuestionGroup(questionGroupId);
    }
}