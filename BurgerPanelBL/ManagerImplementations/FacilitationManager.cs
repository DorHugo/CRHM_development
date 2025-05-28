using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;

namespace BurgerPanelBL.ManagerImplementations;

public class FacilitationManager(IFaciliationRepository repository, IFaciliationRepository faciliationRepository)
    : BaseManager<Facilitation, IFaciliationRepository>(repository), IFacilitationManager
{
    /// <summary>
    ///     Deletes a single facilitation
    /// </summary>
    /// <param name="facilitationId"></param>
    public async Task<bool> DeleteFacilitationByIdAsync(Guid facilitationId)
    {
        return await faciliationRepository.DeleteByIdAsync(facilitationId);
    }

    /// <summary>
    ///     Returns all facilitation's with panel
    /// </summary>
    /// <returns>an IEnumerable of facilitation with their panels</returns>
    public Task<IEnumerable<Facilitation>> GetFacilitationsWithPanels()
    {
        return Repository.ReadAllFacilitationsWithPanels();
    }

    /// <summary>
    ///     Gets all facilitation's from a panel
    /// </summary>
    /// <param name="panelId"></param>
    /// <returns></returns>
    public Task<IEnumerable<Facilitation>> GetFacilitationsFromPanelId(Guid panelId)
    {
        return Repository.ReadFacilitationsFromPanelIdAsync(panelId);
    }
}