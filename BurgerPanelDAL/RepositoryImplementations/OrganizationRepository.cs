using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Organization;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OrganizationRepository : BaseRepository<OrganizationClass>, IOrganizationRepository
{
    public OrganizationRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public OrganizationClass? ReadFirstOrganization()
    {
        return _context.Organizations
            .FirstOrDefault();
    }
    
}