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
}