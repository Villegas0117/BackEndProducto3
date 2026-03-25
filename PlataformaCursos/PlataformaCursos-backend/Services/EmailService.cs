using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Text.Json.Serialization;

namespace PlataformaCursos_backend.Services
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [MaxLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        [MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [JsonIgnore] // No incluir la contraseña en las respuestas JSON
        public string Password { get; set; } = null!;

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public DateTime? LastLogin { get; set; }

        [ForeignKey("Role")]
        public int IdRol { get; set; }

        [JsonIgnore]
        public Role? Role { get; set; }

        // Relaciones
        [JsonIgnore]
        public ICollection<Course>? CoursesCreated { get; set; }

        [JsonIgnore]
        public ICollection<Enrollment>? Enrollments { get; set; }

        [JsonIgnore]
        public ICollection<PasswordRecovery>? PasswordRecoveries { get; set; }
    }
}