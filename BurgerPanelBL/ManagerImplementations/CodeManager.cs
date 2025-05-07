using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class CodeManager : BaseManager<Code, ICodeRepository>, ICodeManager
{
    public CodeManager(ICodeRepository repository) : base(repository)
    {
    }

    public int GetTotalAmountRecruited(string to)
    {
        return Repository.ReadTotalAmountRecruited(to);
    }

    public int GetTotalAmountLogedIn(string questiongroupid)
    {
        return Repository.ReadTotalAmountLogedIn(questiongroupid);
    }

    public int GetTotalAmountParticapating(string questiongroupid)
    {
        return Repository.ReadTotalAmountParticapating(questiongroupid);
    }

    public Task<Code?> GetCodeByCodeString(string code)
    {
        return Repository.ReadCodeByStringCode(code);
    }

    public IEnumerable<Code> GetCodesFromQuestionGroup(Guid questionGroupId)
    {
        return Repository.ReadCodesFromQuestionGroup(questionGroupId);
    }
}