using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IFaciliationRepository : IRepository<Facilitation>
{
    Task<IEnumerable<Facilitation>> ReadFacilitationsFromPanelIdAsync(Guid panelId);
    Task<IEnumerable<Facilitation>> ReadAllFacilitationsWithPanels();
}