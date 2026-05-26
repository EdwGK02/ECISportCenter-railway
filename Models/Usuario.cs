using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECISportCenter.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Documento { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Contrasena { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = string.Empty;

        // FK
        public int TipoUsuarioId { get; set; }

        [JsonIgnore]
        public TipoUsuario? TipoUsuario { get; set; }

        // Relación
        [JsonIgnore]
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}