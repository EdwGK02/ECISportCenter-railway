using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECISportCenter.Models
{
    public class Escenario
    {
        [Key]
        public int IdEscenario { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public TipoEscenario Tipo { get; set; }   
        [Required]
        public decimal PrecioHora { get; set; }

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = string.Empty;

        // Relación
        [JsonIgnore]
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}