using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApiJugadores.Entities;
using WebApiJugadores.Features.Jugadores;

namespace WebApiJugadores.Controllers
{
    [Route("api/JugadoresController")]
    [ApiController]
    public class JugadoresController : ControllerBase
    {
        private readonly JugadoresAppService jugadoresAppService;
        public JugadoresController(JugadoresAppService jugadoresAppService)
        {
            this.jugadoresAppService = jugadoresAppService;
        }

        [HttpGet]
        [Route("Jugadores")]
        public IActionResult ObtenerJugadores()
        {
            List<Jugador> jugadores = jugadoresAppService.ObtenerJugadores();
            return Ok(jugadores);
        }

        [HttpGet]
        [Route("JugadoresporId/{Id}")]
        public IActionResult ObtenerPeliculaporId([FromRoute] int Id)
        {
            return Ok(jugadoresAppService.ObtenerJugadorId(Id));
        }

        [HttpPost]
        [Route("AgregarJugador")]
        public IActionResult GuadarJugador([FromBody] Jugador jugador)
        {
            jugadoresAppService.GuadarJugador(jugador);
            return Ok("Jugador agregado exitosamente.");
        }

        [HttpPut]
        [Route("Actualizarjugador")]
        public IActionResult ActualizarPelicula([FromBody] Jugador jugador)
        {
            jugadoresAppService.ActualizarJugador(jugador);
            return Ok("Jugador actualizado exitosamente");
        }

        [HttpDelete]
        [Route("EliminarJugador/{id}")]
        public IActionResult EliminarJugador([FromRoute] int id)
        {
            jugadoresAppService.EliminarJugador(id);
            return Ok("Jugador eliminado exitosamente");
        }
    }
}
