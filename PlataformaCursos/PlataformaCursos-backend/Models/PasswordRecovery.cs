using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlataformaCursos_backend.Models
{
    /// <summary>
    /// Tabla: RECUPERACION_PASSWORD
    /// </summary>
    public class PasswordRecovery
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_recuperacion")]
        public int IdRecuperacion { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("token")]
        public string Token { get; set; } = null!;

        [Required]
        [Column("fecha_expiracion")]
        public DateTime FechaExpiracion { get; set; }

        [Required]
        [Column("usado")]
        public bool Usado { get; set; }

        // Relaciones
        [ForeignKey("IdUsuario")]
        [JsonIgnore]
        public User? User { get; set; }
    }
}