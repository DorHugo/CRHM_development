using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class FacilitationRepository : BaseRepository<Facilitation>, IFaciliationRepository
{
    public FacilitationRepository(BurgerPanelDbContext context) : base(context)
    {
    }
    
    public void RemoveFacilitationById(Guid facilitationId)
    {
        Context.Facilitations
            .Remove(Context.Facilitations.Find(facilitationId)!);
        Context.SaveChanges();
    }

    public async Task<List<Facilitation>> ReadFacilitationsWithPanels()
    {
        return await DbSet.Include(f => f.Panel).ToListAsync();
    }
}