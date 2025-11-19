using Microsoft.AspNetCore.Mvc;
using BACK.Models;
using BACK.Services;

namespace BACK.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartidoController : ControllerBase
    {
        private readonly IPartidoService _partidoService;

        public PartidoController(IPartidoService partidoService)
        {
            _partidoService = partidoService;
        }

        // GET: api/Partido
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Partido>>> GetPartidos()
        {
            try
            {
                var partidos = await _partidoService.GetAllPartidosAsync();
                return Ok(partidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: api/Partido/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Partido>> GetPartido(int id)
        {
            try
            {
                var partido = await _partidoService.GetPartidoByIdAsync(id);

                if (partido == null)
                {
                    return NotFound($"No se encontró el partido con ID {id}");
                }

                return Ok(partido);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // POST: api/Partido
        [HttpPost]
        public async Task<ActionResult<Partido>> PostPartido(Partido partido)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var nuevoPartido = await _partidoService.CreatePartidoAsync(partido);
                return CreatedAtAction(nameof(GetPartido), new { id = nuevoPartido.Id }, nuevoPartido);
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

        // PUT: api/Partido/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPartido(int id, Partido partido)
        {
            try
            {
                if (id != partido.Id)
                {
                    return BadRequest("El ID del partido no coincide");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var partidoActualizado = await _partidoService.UpdatePartidoAsync(id, partido);

                if (partidoActualizado == null)
                {
                    return NotFound($"No se encontró el partido con ID {id}");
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

        // DELETE: api/Partido/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePartido(int id)
        {
            try
            {
                var resultado = await _partidoService.DeletePartidoAsync(id);

                if (!resultado)
                {
                    return NotFound($"No se encontró el partido con ID {id}");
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