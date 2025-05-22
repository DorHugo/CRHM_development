using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;

namespace BurgerPanelBL.ManagerInterfaces;

public interface IOptionManager : IManager<Option>
{
    Task<OrganizationOption> GetOrganizationOptionByGuid(Guid id);
}