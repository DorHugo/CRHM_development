using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class WebTextStorageRepository(BurgerPanelDbContext context)
    : BaseRepository<WebTextStorage>(context), IWebTextStorageRepository
{
    /// <summary>
    ///     Reads the text for the homepage
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<WebTextStorage>> ReadHomePageTextAsync()
    {
        return await Context.WebTextStorages.Where(wts => wts.WebPageType == WebPage.HomePage).ToListAsync();
    }

    /// <summary>
    ///     Reads the text for the page of all the phases
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<WebTextStorage>> ReadPhasePageTextAsync()
    {
        return await Context.WebTextStorages.Where(wts => wts.WebPageType == WebPage.PhasePage).ToListAsync();
    }
}