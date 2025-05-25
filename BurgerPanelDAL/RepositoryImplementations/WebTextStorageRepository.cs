using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain;

namespace BurgerPanelDAL.RepositoryImplementations;

public class WebTextStorageRepository : BaseRepository<WebTextStorage>, IWebTextStorageRepository
{
    public WebTextStorageRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public IEnumerable<WebTextStorage> ReadHomePageText()
    {
        return Context.WebTextStorages.Where(wts => wts.WebPageType == WebPage.HomePage);
    }

    public IEnumerable<WebTextStorage> ReadPhasePageText()
    {
        return Context.WebTextStorages.Where(wts => wts.WebPageType == WebPage.PhasePage);
    }
}