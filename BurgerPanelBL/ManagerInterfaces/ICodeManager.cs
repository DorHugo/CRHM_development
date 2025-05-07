using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface ICodeManager : IManager<Code>
{
    int GetTotalAmountRecruited(string to);
    int GetTotalAmountLogedIn(string questiongroupid);
    int GetTotalAmountParticapating(string questiongroupid);
    Task<Code?> GetCodeByCodeString(string code);
    IEnumerable<Code> GetCodesFromQuestionGroup(Guid questionGroupId);
}