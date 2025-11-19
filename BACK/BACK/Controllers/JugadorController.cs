using Microsoft.AspNetCore.Mvc;
using BACK.Models;
using BACK.Services;

namespace BACK.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JugadorController : ControllerBase
    {
        private readonly IJugadorService _jugadorService;

        public JugadorController(IJugadorService jugadorService)
        {
            _jugadorService = jugadorService;
        }

        // GET: api/Jugador
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Jugador>>> GetJugadores()
        {
            try
            {
                var jugadores = await _jugadorService.GetAllJugadoresAsync();
                return Ok(jugadores);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: api/Jugador/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Jugador>> GetJugador(int id)
        {
            try
            {
                var jugador = await _jugadorService.GetJugadorByIdAsync(id);
                if (jugador == null)
                {
                    return NotFound($"No se encontró el jugador con ID {id}");
                }
                return Ok(jugador);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // POST: api/Jugador
        [HttpPost]
        public async Task<ActionResult<Jugador>> PostJugador([FromBody] Jugador jugador)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var nuevoJugador = await _jugadorService.CreateJugadorAsync(jugador);
                return CreatedAtAction(nameof(GetJugador), new { id = nuevoJugador.Id }, nuevoJugador);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // PUT: api/Jugador/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutJugador(int id, [FromBody] Jugador jugador)
        {
            try
            {
                if (id != jugador.Id)
                {
                    return BadRequest("El ID del jugador no coincide");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var jugadorActualizado = await _jugadorService.UpdateJugadorAsync(id, jugador);
                if (jugadorActualizado == null)
                {
                    return NotFound($"No se encontró el jugador con ID {id}");
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // DELETE: api/Jugador/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJugador(int id)
        {
            try
            {
                var resultado = await _jugadorService.DeleteJugadorAsync(id);
                if (!resultado)
                {
                    return NotFound($"No se encontró el jugador con ID {id}");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}