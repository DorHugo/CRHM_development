using BurgerPanelBL.GenericManager;
using BurgerPanelBL.ManagerInterfaces;
using BurgerPanelDAL.RepositoryInterfaces;
using BurgerPanelDomain.Ticket;

namespace BurgerPanelBL.ManagerImplementations;

public class TicketManager(ITicketRepository repository)
    : BaseManager<Ticket, ITicketRepository>(repository), ITicketManager
{
    /// <summary>
    ///     Gets all tickets that are open and do not have an admin assigned to them
    /// </summary>
    /// <returns>An IEnumerable of Ticket</returns>
    public Task<IEnumerable<Ticket>> GetAllTicketsThatAreOpenWithoutAnAssignedUser()
    {
        return Repository.ReadAllTicketsThatAreOpenWithoutAnAssignedUserAsync();
    }

    /// <summary>
    ///     Gets all tickets with its assigned user
    /// </summary>
    /// <returns>An IEnumerable of ticket</returns>
    public Task<IEnumerable<Ticket>> GetAllTicketsWithAssignedUser()
    {
        return Repository.ReadAllTicketsWithAssignedUserAsync();
    }

    /// <summary>
    ///     Counts all tickets of a certain status, if no status is given it counts all tickets
    /// </summary>
    /// <param name="status"></param>
    /// <returns>The amount of tickets</returns>
    public Task<int> CountTickets(TicketStatus? status = null)
    {
        return Repository.CountTicketsAsync(status);
    }

    /// <summary>
    ///     Reads a ticket with its assigned user by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns>A single ticket (nullable)</returns>
    public Task<Ticket?> GetTicketWithAssignedUser(Guid id)
    {
        return Repository.ReadTicketWithAssignedUserAsync(id);
    }
}