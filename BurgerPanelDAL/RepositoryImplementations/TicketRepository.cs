using BurgerPanelDAL.DBContext_package;
using BurgerPanelDAL.GenericRepository;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Ticket;
using Microsoft.EntityFrameworkCore;

namespace BurgerPanelDAL.RepositoryImplementations;

public class TicketRepository(BurgerPanelDbContext context) : BaseRepository<Ticket>(context), ITicketRepository
{
    /// <summary>
    /// Returns all tickets with its assigned user, no filter on tenant
    /// </summary>
    /// <returns>An IEnumerable of Ticket</returns>
    public async Task<IEnumerable<Ticket>> ReadAllTicketsWithAssignedUserAsync()
    {
        return await DbSet.IgnoreQueryFilters().Include(t => t.AssignedToUser).ToListAsync();
    }

    /// <summary>
    /// Returns all tickets that are open and do not have an admin currently working on them, no filter on tenant
    /// </summary>
    /// <returns>An IEnumerable of Ticket</returns>
    public async Task<IEnumerable<Ticket>> ReadAllTicketsThatAreOpenWithoutAnAssignedUserAsync()
    {
        return await DbSet.IgnoreQueryFilters().Include(t => t.AssignedToUser).Where(t => t.AssignedToUser == null && t.Status == TicketStatus.Open).ToListAsync();
    }
    
    /// <summary>
    /// Counts tickets of a certain status. If no status is given, it counts all tickets
    /// </summary>
    /// <param name="status"></param>
    /// <returns>The amount of tickets</returns>
    public async Task<int> CountTicketsAsync(TicketStatus? status = null)
    {
        if (status == null)
        {
            return await DbSet.IgnoreQueryFilters().CountAsync();
        }
        return await DbSet.IgnoreQueryFilters().CountAsync(t => t.Status == status);
    }
    
    /// <summary>
    /// Returns a ticket with its assigned user
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A single ticket (nullable)</returns>
    public async Task<Ticket?> ReadTicketWithAssignedUserAsync(Guid id)
    {
        return await DbSet.IgnoreQueryFilters().Include(t => t.AssignedToUser).SingleOrDefaultAsync(t => t.Id == id);
    }
}