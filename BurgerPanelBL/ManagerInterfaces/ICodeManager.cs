using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface ICodeManager : IManager<Code>
{
    Task<Code?> GetCodeByCodeString(string code);
    IEnumerable<Code> GetCodesFromQuestionGroup(Guid questionGroupId);
}