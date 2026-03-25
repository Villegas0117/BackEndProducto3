using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlataformaCursos_backend.Models
{
    /// <summary>
    /// Tabla: ROLES
    /// </summary>
    public class Role
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_rol")]
        public int IdRol { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nombre")]
        public string Nombre { get; set; } = null!;

        [MaxLength(200)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        // Relación: Un rol tiene muchos usuarios
        [JsonIgnore]
        public ICollection<User>? Users { get; set; }
    }
}