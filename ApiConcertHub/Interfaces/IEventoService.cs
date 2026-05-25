using ApiConcertHub.Models;
namespace ApiConcertHub.Interfaces

{
    public interface IEventoService
    {
        Task<List<Eventos>> GetAll();
        Task<Eventos> GetById(Guid id);
        Task<Eventos> Create(Eventos evento);
        Task<bool> Edit(Guid id, Eventos editEvent);
        Task<int> ChangeStatus(Guid id);
    }
}
