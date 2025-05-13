using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OptionRepository : BaseRepository<Option>, IOptionRepository
{
    public OptionRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public async Task<OrganizationOption> ReadOrganizationOptionByGuidAsync(Guid id)
    {
        return await _context.OrganizationOptions.SingleAsync(oo => oo.OptionId.Equals(id));
    }

    public string? ReadOptionTextById(Guid optionId)
    {
       return _context.Options
            .Where(o => o.OptionId == optionId)
            .Select(o => o.OptionText)
            .FirstOrDefault();
    }
}