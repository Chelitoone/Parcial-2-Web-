using Microsoft.AspNetCore.Mvc;
using BACK.Models;
using BACK.Services;

namespace BACK.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipoController : ControllerBase
    {
        private readonly IEquipoService _equipoService;

        public EquipoController(IEquipoService equipoService)
        {
            _equipoService = equipoService;
        }

        // GET: api/Equipo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipo>>> GetEquipos()
        {
            try
            {
                var equipos = await _equipoService.GetAllEquiposAsync();
                return Ok(equipos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: api/Equipo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Equipo>> GetEquipo(int id)
        {
            try
            {
                var equipo = await _equipoService.GetEquipoByIdAsync(id);
                if (equipo == null)
                {
                    return NotFound($"No se encontró el equipo con ID {id}");
                }
                return Ok(equipo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // POST: api/Equipo
        [HttpPost]
        public async Task<ActionResult<Equipo>> PostEquipo([FromBody] Equipo equipo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var nuevoEquipo = await _equipoService.CreateEquipoAsync(equipo);
                return CreatedAtAction(nameof(GetEquipo), new { id = nuevoEquipo.Id }, nuevoEquipo);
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

        // PUT: api/Equipo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEquipo(int id, [FromBody] Equipo equipo)
        {
            try
            {
                if (id != equipo.Id)
                {
                    return BadRequest("El ID del equipo no coincide");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var equipoActualizado = await _equipoService.UpdateEquipoAsync(id, equipo);
                if (equipoActualizado == null)
                {
                    return NotFound($"No se encontró el equipo con ID {id}");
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

        // DELETE: api/Equipo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipo(int id)
        {
            try
            {
                var resultado = await _equipoService.DeleteEquipoAsync(id);
                if (!resultado)
                {
                    return NotFound($"No se encontró el equipo con ID {id}");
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