using System.ComponentModel.DataAnnotations;

namespace BACK.Models
{
    public class Partido
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "La fecha del partido es obligatoria")]
        public DateTime Fecha { get; set; }
        
        // Clave foránea para el equipo local
        public int IdEquipoLocal { get; set; }
        
        // Clave foránea para el equipo visitante
        public int IdEquipoVisitante { get; set; }
        
        [Range(0, 20, ErrorMessage = "Los goles deben estar entre 0 y 20")]
        public int GolesLocal { get; set; }
        
        [Range(0, 20, ErrorMessage = "Los goles deben estar entre 0 y 20")]
        public int GolesVisitante { get; set; }
        
        // Propiedades de navegación
        public virtual Equipo? EquipoLocal { get; set; }
        
        public virtual Equipo? EquipoVisitante { get; set; }
    }
}