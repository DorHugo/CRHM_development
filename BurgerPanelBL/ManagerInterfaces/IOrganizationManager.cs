using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Organization;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOrganizationManager : IManager<OrganizationClass>
{
    OrganizationClass GetFirstOrganization();
}