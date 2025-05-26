using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IFaciliationRepository :  IRepository<Facilitation>
{
    void RemoveFacilitationById(Guid organizationId);
    Task<List<Facilitation>> ReadFacilitationsWithPanels();
    IEnumerable<Facilitation> ReadFacilitationsFromPanelId(Guid panelId);
    Task<IEnumerable<Facilitation>> ReadAllFacilitationsWithPanels();
}