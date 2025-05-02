using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Panel;
using BurgerPanelDomain.Recruitment;
using BurgerPanelDomain.User;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class PanelRepository : BaseRepository<PanelClass>, IPanelRepository
{
    public PanelRepository(BurgerPanelDbContext context) : base(context)
    {
    }

    public PanelClass ReadByName(string test)
    {
        return _context.Panels.Where(p => p.Topic == test).SingleOrDefault();
    }

    public void AddNewPanelParticipant(PanelParticipant panelParticipant)
    {
          _context.PanelParticipants.Add(panelParticipant);
          _context.SaveChanges();
          
    }

    public IEnumerable<PanelClass> ReadPanelsFromOrganizationId(Guid organizationId)
    {
        return _context.Panels.Where(panel => panel.Organization.OrganizationId == organizationId).ToList();
    }

    public PanelClass ReadPanelFromPanelLidByUser(UserClass? user)
    {
        return _context.Panels.Include(e => e.Enquete)
            .ThenInclude(q => q.Questions)
            .ThenInclude(o => o.Options)
            .Where(p => p.Participants.Any(participant => participant.User == user)).SingleOrDefault();
    }
}