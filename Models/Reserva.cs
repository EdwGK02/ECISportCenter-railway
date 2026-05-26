using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECISportCenter.Models
{
    public class Reserva
    {
        [Key]
        public int IdReserva { get; set; }

        public string CodigoReserva { get; set; } = string.Empty;

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = "Pendiente";

        public string MetodoPago { get; set; } = "";

        public int IdUsuario { get; set; }

        [JsonIgnore]
        public Usuario? Usuario { get; set; }

        public int IdEscenario { get; set; }

        public Escenario? Escenario { get; set; }

        [JsonIgnore]
        public Pago? Pago { get; set; }
    }
}