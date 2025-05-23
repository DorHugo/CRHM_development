using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IFaciliationRepository : IRepository<Facilitation>
{
    Task<IEnumerable<Facilitation>> ReadAllFacilitationsWithPanels();
}