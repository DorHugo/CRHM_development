using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Organization;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OptionRepository : BaseRepository<Option>, IOptionRepository
{
    /// <summary>
    /// Returns the text from the provided option
    /// </summary>
    /// <param name="optionId"></param>
    /// <returns>The optionText</returns>
    public async Task<string?> ReadOptionTextByIdAsync(Guid optionId)
    {
    }

    public async Task<OrganizationOption> ReadOrganizationOptionByGuidAsync(Guid id)
    {
        return await _context.OrganizationOptions.SingleAsync(oo => oo.OptionId.Equals(id));
    }

    public string? ReadOptionTextById(Guid optionId)
    {
        return await Context.Options
            .Where(o => o.OptionId == optionId)
            .Select(o => o.OptionText)
            .SingleOrDefaultAsync();
    }
}