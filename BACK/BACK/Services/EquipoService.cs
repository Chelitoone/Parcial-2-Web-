using Microsoft.EntityFrameworkCore;
using BACK.Data;
using BACK.Models;

namespace BACK.Services
{
    public interface IEquipoService
    {
        Task<List<Equipo>> GetAllEquiposAsync();
        Task<Equipo?> GetEquipoByIdAsync(int id);
        Task<Equipo> CreateEquipoAsync(Equipo equipo);
        Task<Equipo?> UpdateEquipoAsync(int id, Equipo equipo);
        Task<bool> DeleteEquipoAsync(int id);
    }

    public class EquipoService : IEquipoService
    {
        private readonly ApplicationDbContext _context;

        public EquipoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Equipo>> GetAllEquiposAsync()
        {
            return await _context.Teams
                .FromSqlRaw("EXEC sp_GetAllTeams")
                .ToListAsync();
        }

        public async Task<Equipo?> GetEquipoByIdAsync(int id)
        {
            return await _context.Teams
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Equipo> CreateEquipoAsync(Equipo equipo)
        {
            if (string.IsNullOrWhiteSpace(equipo.Nombre))
                throw new ArgumentException("El nombre del equipo es requerido");

            _context.Teams.Add(equipo);
            await _context.SaveChangesAsync();
            return equipo;
        }

        public async Task<Equipo?> UpdateEquipoAsync(int id, Equipo equipo)
        {
            var equipoExistente = await _context.Teams.FindAsync(id);
            if (equipoExistente == null)
                return null;

            if (string.IsNullOrWhiteSpace(equipo.Nombre))
                throw new ArgumentException("El nombre del equipo es requerido");

            equipoExistente.Nombre = equipo.Nombre;
            equipoExistente.Ciudad = equipo.Ciudad;
            equipoExistente.Estadio = equipo.Estadio;
            equipoExistente.AnioFundacion = equipo.AnioFundacion; // SIN TILDE

            await _context.SaveChangesAsync();
            return equipoExistente;
        }

        public async Task<bool> DeleteEquipoAsync(int id)
        {
            var equipo = await _context.Teams.FindAsync(id);
            if (equipo == null)
                return false;

            _context.Teams.Remove(equipo);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}