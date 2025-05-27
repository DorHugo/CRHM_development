using BurgerPanelBL.GenericManager;
using BurgerPanelDomain.Ticket;

namespace BurgerPanelBL.ManagerInterfaces;

public interface ITicketManager : IManager<Ticket>
{
    Task<IEnumerable<Ticket>> GetAllTicketsThatAreOpenWithoutAnAssignedUser();
    Task<IEnumerable<Ticket>> GetAllTicketsWithAssignedUser();
    Task<int> CountTickets(TicketStatus? status = null);
    Task<Ticket?> GetTicketWithAssignedUser(Guid id);
}