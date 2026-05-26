using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECISportCenter.Models
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        public decimal Monto { get; set; }

        [Required]
        public DateTime FechaPago { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Estado { get; set; } = string.Empty;

        // 🔹 FK Reserva
        public int IdReserva { get; set; }

        [JsonIgnore]
        public Reserva? Reserva { get; set; }   
    }
}