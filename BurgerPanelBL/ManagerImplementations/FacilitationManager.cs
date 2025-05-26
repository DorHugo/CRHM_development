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
    ///     Returns all facilitations with panel
    /// </summary>
    /// <returns>an IEnumerable of facilitation with their panels</returns>
    public Task<IEnumerable<Facilitation>> GetFacilitationsWithPanels()
    {
        return Repository.ReadAllFacilitationsWithPanels();
    }

    public void DeleteFacilitationById(Guid facilitationId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Facilitation> GetFacilitationsFromPanelId(Guid panelId)
    {
        return Repository.ReadFacilitationsFromPanelId(panelId);
    }
}