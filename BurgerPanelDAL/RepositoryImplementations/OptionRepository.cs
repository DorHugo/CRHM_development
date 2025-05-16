using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Recruitment;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class OptionRepository(BurgerPanelDbContext context) : BaseRepository<Option>(context), IOptionRepository
{
    /// <summary>
    /// Returns the text from the provided option
    /// </summary>
    /// <param name="optionId"></param>
    /// <returns>The optionText</returns>
    public async Task<string?> ReadOptionTextByIdAsync(Guid optionId)
    {
        return await Context.Options
            .Where(o => o.OptionId == optionId)
            .Select(o => o.OptionText)
            .SingleOrDefaultAsync();
    }
}