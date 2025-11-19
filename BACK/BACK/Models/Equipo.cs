using System.ComponentModel.DataAnnotations;

namespace BACK.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El nombre del equipo es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "La ciudad es obligatoria")]
        [StringLength(100, ErrorMessage = "La ciudad no puede exceder 100 caracteres")]
        public string Ciudad { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "El estadio es obligatorio")]
        [StringLength(100, ErrorMessage = "El estadio no puede exceder 100 caracteres")]
        public string Estadio { get; set; } = string.Empty;
        
        [Range(1800, 2024, ErrorMessage = "El año de fundación debe ser entre 1800 y 2024")]
        public int AnioFundacion { get; set; }  // CAMBIADO A SIN TILDE
        
        // Relaciones
        public virtual ICollection<Jugador>? Jugadores { get; set; }
        public virtual ICollection<Partido>? PartidosLocal { get; set; }
        public virtual ICollection<Partido>? PartidosVisitante { get; set; }
    }
}