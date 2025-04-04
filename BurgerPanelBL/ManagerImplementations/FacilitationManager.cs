using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerImplementations;

public class FacilitationManager : BaseManager<Facilitation, IFaciliationRepository>, IFacilitationManager
{
    public FacilitationManager(IFaciliationRepository repository) : base(repository)
    {
    }
}