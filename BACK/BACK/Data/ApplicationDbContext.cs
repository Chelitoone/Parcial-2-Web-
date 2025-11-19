using Microsoft.EntityFrameworkCore;
using BACK.Models;

namespace BACK.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets para cada entidad
        public DbSet<Equipo> Teams { get; set; }
        public DbSet<Jugador> Players { get; set; }
        public DbSet<Partido> Matches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones y restricciones
            modelBuilder.Entity<Jugador>()
                .HasOne(j => j.Equipo)
                .WithMany(e => e.Jugadores)
                .HasForeignKey(j => j.IdEquipo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.EquipoLocal)
                .WithMany(e => e.PartidosLocal)
                .HasForeignKey(p => p.IdEquipoLocal)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.EquipoVisitante)
                .WithMany(e => e.PartidosVisitante)
                .HasForeignKey(p => p.IdEquipoVisitante)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}