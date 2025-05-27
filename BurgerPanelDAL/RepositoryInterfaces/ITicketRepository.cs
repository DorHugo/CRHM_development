using BurgerPanelDAL.GenericRepository;
using BurgerPanelDomain.Ticket;

namespace BurgerPanelDAL.RepositoryInterfaces;

public interface ITicketRepository : IRepository<Ticket>
{
    Task<IEnumerable<Ticket>> ReadAllTicketsWithAssignedUserAsync();
    Task<IEnumerable<Ticket>> ReadAllTicketsThatAreOpenWithoutAnAssignedUserAsync();
    Task<int> CountTicketsAsync(TicketStatus? status = null);
    Task<Ticket?> ReadTicketWithAssignedUserAsync(Guid id);
}