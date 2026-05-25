using ApiConcertHub.Models;

namespace ApiConcertHub.Interfaces
{
    public interface IClientService
    {
        Task<Clients> Create (Clients client);
    }
}
