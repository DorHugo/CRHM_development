using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.User;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IPanelRepository : IRepository<PanelClass>
{
    PanelClass ReadByName(string test);
    void AddNewPanelParticipant(PanelParticipant panelParticipant);
    IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId);
    PanelClass ReadPanelFromPanelLidByUser(UserClass? user);
}