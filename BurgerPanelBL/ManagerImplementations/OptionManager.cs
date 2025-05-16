using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerImplementations;

public class OptionManager : BaseManager<Option, IOptionRepository>,
    IOptionManager
{
    public OptionManager(IOptionRepository repository) : base(repository)
    {
    }
}