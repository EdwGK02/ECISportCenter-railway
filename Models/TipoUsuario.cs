using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECISportCenter.Models
{
    public class TipoUsuario
    {
        [Key]
        public int IdTipoUsuario { get; set; }

        [Required]
        [StringLength(50)]
        public string Descripcion { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}