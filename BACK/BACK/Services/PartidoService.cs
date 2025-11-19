using Microsoft.EntityFrameworkCore;
using BACK.Data;
using BACK.Models;

namespace BACK.Services
{
    public interface IPartidoService
    {
        Task<List<Partido>> GetAllPartidosAsync();
        Task<Partido?> GetPartidoByIdAsync(int id);
        Task<Partido> CreatePartidoAsync(Partido partido);
        Task<Partido?> UpdatePartidoAsync(int id, Partido partido);
        Task<bool> DeletePartidoAsync(int id);
    }

    public class PartidoService : IPartidoService
    {
        private readonly ApplicationDbContext _context;

        public PartidoService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Usar procedimiento almacenado para obtener todos los partidos
        public async Task<List<Partido>> GetAllPartidosAsync()
        {
            return await _context.Matches
                .FromSqlRaw("EXEC sp_GetAllMatches")
                .ToListAsync();
        }

        // Obtener partido por ID usando Entity Framework
        public async Task<Partido?> GetPartidoByIdAsync(int id)
        {
            return await _context.Matches
                .Include(p => p.EquipoLocal)
                .Include(p => p.EquipoVisitante)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Crear nuevo partido usando Entity Framework
        public async Task<Partido> CreatePartidoAsync(Partido partido)
        {
            // Validación básica
            if (partido.IdEquipoLocal == partido.IdEquipoVisitante)
                throw new ArgumentException("El equipo local y visitante no pueden ser el mismo");

            // Verificar que los equipos existen
            var equipoLocalExiste = await _context.Teams.AnyAsync(e => e.Id == partido.IdEquipoLocal);
            var equipoVisitanteExiste = await _context.Teams.AnyAsync(e => e.Id == partido.IdEquipoVisitante);

            if (!equipoLocalExiste || !equipoVisitanteExiste)
                throw new ArgumentException("Uno o ambos equipos no existen");

            _context.Matches.Add(partido);
            await _context.SaveChangesAsync();
            return partido;
        }

        // Actualizar partido usando Entity Framework
        public async Task<Partido?> UpdatePartidoAsync(int id, Partido partido)
        {
            var partidoExistente = await _context.Matches.FindAsync(id);
            if (partidoExistente == null)
                return null;

            // Validación básica
            if (partido.IdEquipoLocal == partido.IdEquipoVisitante)
                throw new ArgumentException("El equipo local y visitante no pueden ser el mismo");

            // Verificar que los equipos existen
            var equipoLocalExiste = await _context.Teams.AnyAsync(e => e.Id == partido.IdEquipoLocal);
            var equipoVisitanteExiste = await _context.Teams.AnyAsync(e => e.Id == partido.IdEquipoVisitante);

            if (!equipoLocalExiste || !equipoVisitanteExiste)
                throw new ArgumentException("Uno o ambos equipos no existen");

            // Actualizar propiedades
            partidoExistente.Fecha = partido.Fecha;
            partidoExistente.IdEquipoLocal = partido.IdEquipoLocal;
            partidoExistente.IdEquipoVisitante = partido.IdEquipoVisitante;
            partidoExistente.GolesLocal = partido.GolesLocal;
            partidoExistente.GolesVisitante = partido.GolesVisitante;

            await _context.SaveChangesAsync();
            return partidoExistente;
        }

        // Eliminar partido usando Entity Framework
        public async Task<bool> DeletePartidoAsync(int id)
        {
            var partido = await _context.Matches.FindAsync(id);
            if (partido == null)
                return false;

            _context.Matches.Remove(partido);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}