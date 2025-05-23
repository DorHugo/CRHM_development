using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryImplementations;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BurgerPanelBL.ManagerImplementations;

public class FacilitationManager : BaseManager<Facilitation, IFaciliationRepository>, IFacilitationManager
{
  private readonly IFaciliationRepository _faciliationRepository;
    
    public FacilitationManager(IFaciliationRepository repository, IFaciliationRepository faciliationRepository) : base(repository)
    {
        _faciliationRepository = faciliationRepository;
    }
    
    public void DeleteFacilitationById(Guid facilitationId)
    {
        _faciliationRepository.RemoveFacilitationById(facilitationId);
    }

    public Task<List<Facilitation>> GetFacilitationsWithPanels()
    {
        return Repository.ReadFacilitationsWithPanels();
    }

    public IEnumerable<Facilitation> GetFacilitationsFromPanelId(Guid panelId)
    {
        return Repository.ReadFacilitationsFromPanelId(panelId);
    }
}