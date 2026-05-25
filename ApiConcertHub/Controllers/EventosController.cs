using ApiConcertHub.Interfaces;
using ApiConcertHub.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiConcertHub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "admin")]
    public class EventosController : Controller
    {
        private readonly IEventoService _eventoService;

        public EventosController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _eventoService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _eventoService.GetById(id);
            return result != null ? Ok(result) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Eventos newEvent)
        {
            var created = await _eventoService.Create(newEvent);
            return CreatedAtAction(nameof(GetById), new { id = created.id_evento }, newEvent);
        }

        [HttpPut]
        public async Task<IActionResult> Edit(Guid id, Eventos editEvent)
        {
            var edited = await _eventoService.Edit(id, editEvent);
            return edited ? Ok(true) : NotFound();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> ChangeStatus(Guid id)
        {
            var state = await _eventoService.ChangeStatus(id);
            var message = state == 1 ? "Active" : "Inactive";
            return state == -1 ? NotFound() : Ok(message);
        }
    }

}
