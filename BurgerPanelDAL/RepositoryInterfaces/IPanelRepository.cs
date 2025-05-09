using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Panel;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    Task<int> GetAmountOfPanelsAsync();
    Task<IEnumerable<PanelClass>> GetPanelsForTenantAsync(string tenantId);
    PanelClass ReadByName(string test);
    void AddNewPanelParticipant(PanelParticipant panelParticipant);
    IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId);
}