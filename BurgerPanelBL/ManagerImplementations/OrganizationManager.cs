using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Organization;

namespace BurgerPanelBL.ManagerImplementations;

public class OrganizationManager : BaseManager<OrganizationClass, IOrganizationRepository>, IOrganizationManager
{
    
    private readonly IOrganizationRepository _organizationRepository;
    public OrganizationManager(IOrganizationRepository repository, IOrganizationRepository organizationRepository) : base(repository)
    {
        _organizationRepository = organizationRepository;
    }
    
    public OrganizationClass GetFirstOrganization()
    {
        var result = _organizationRepository.ReadFirstOrganization();
        return result ?? throw new Exception("Organization not found");
    }
    
}