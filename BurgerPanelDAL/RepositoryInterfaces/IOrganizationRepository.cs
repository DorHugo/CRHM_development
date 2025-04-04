using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Organization;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface IOrganizationRepository : IRepository<OrganizationClass>
{
    OrganizationClass? ReadFirstOrganization();
}