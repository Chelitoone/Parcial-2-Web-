using Microsoft.EntityFrameworkCore;
using BACK.Data;
using BACK.Models;

namespace BACK.Services
{
    public interface IJugadorService
    {
        Task<List<Jugador>> GetAllJugadoresAsync();
        Task<Jugador?> GetJugadorByIdAsync(int id);
        Task<Jugador> CreateJugadorAsync(Jugador jugador);
        Task<Jugador?> UpdateJugadorAsync(int id, Jugador jugador);
        Task<bool> DeleteJugadorAsync(int id);
    }

    public class JugadorService : IJugadorService
    {
        private readonly ApplicationDbContext _context;

        public JugadorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Jugador>> GetAllJugadoresAsync()
        {
            return await _context.Players
                .FromSqlRaw("EXEC sp_GetAllPlayers")
                .ToListAsync();
        }

        public async Task<Jugador?> GetJugadorByIdAsync(int id)
        {
            return await _context.Players
                .Include(j => j.Equipo)
                .FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<Jugador> CreateJugadorAsync(Jugador jugador)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(jugador.Nombre))
                throw new ArgumentException("El nombre del jugador es requerido");

            // Verificar que el equipo existe
            var equipoExiste = await _context.Teams.AnyAsync(e => e.Id == jugador.IdEquipo);
            if (!equipoExiste)
                throw new ArgumentException("El equipo especificado no existe");

            _context.Players.Add(jugador);
            await _context.SaveChangesAsync();
            return jugador;
        }

        public async Task<Jugador?> UpdateJugadorAsync(int id, Jugador jugador)
        {
            var jugadorExistente = await _context.Players.FindAsync(id);
            if (jugadorExistente == null)
                return null;

            // Validación básica
            if (string.IsNullOrWhiteSpace(jugador.Nombre))
                throw new ArgumentException("El nombre del jugador es requerido");

            // Verificar que el equipo existe
            var equipoExiste = await _context.Teams.AnyAsync(e => e.Id == jugador.IdEquipo);
            if (!equipoExiste)
                throw new ArgumentException("El equipo especificado no existe");

            // Actualizar propiedades
            jugadorExistente.Nombre = jugador.Nombre;
            jugadorExistente.Posicion = jugador.Posicion; // SIN TILDE
            jugadorExistente.Edad = jugador.Edad;
            jugadorExistente.IdEquipo = jugador.IdEquipo;

            await _context.SaveChangesAsync();
            return jugadorExistente;
        }

        public async Task<bool> DeleteJugadorAsync(int id)
        {
            var jugador = await _context.Players.FindAsync(id);
            if (jugador == null)
                return false;

            _context.Players.Remove(jugador);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}