using ApiConcertHub.Models;

namespace ApiConcertHub.Interfaces
{
    public interface ITicketService
    {
        Task<Tickets> Create(Tickets ticket);
        Task<List<Tickets>> GetByClientId(Guid id, string identifier);

    }
}

