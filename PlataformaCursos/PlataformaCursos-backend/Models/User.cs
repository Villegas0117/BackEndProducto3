using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlataformaCursos_backend.Models
{
    /// <summary>
    /// Tabla: USUARIOS
    /// </summary>
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        [Column("email")]
        public string Email { get; set; } = null!;

        [Required]
        [Column("password")]
        [JsonIgnore] // No incluir la contraseña en las respuestas JSON
        public string Password { get; set; } = null!;

        [Required]
        [Column("id_rol")]
        public int IdRol { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        // Relaciones
        [ForeignKey("IdRol")]
        [JsonIgnore]
        public Role? Role { get; set; }

        [JsonIgnore]
        public ICollection<Course>? CoursesCreated { get; set; } // Cursos que creó (si es instructor)

        [JsonIgnore]
        public ICollection<Enrollment>? Enrollments { get; set; } // Cursos en los que está inscrito

        [JsonIgnore]
        public ICollection<PasswordRecovery>? PasswordRecoveries { get; set; } // Solicitudes de recuperación
    }
}