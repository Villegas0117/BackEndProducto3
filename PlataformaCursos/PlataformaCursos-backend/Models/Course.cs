using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlataformaCursos_backend.Models
{
    /// <summary>
    /// Tabla: CURSOS
    /// </summary>
    public class Course
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_curso")]
        public int IdCurso { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("titulo")]
        public string Titulo { get; set; } = null!;

        [MaxLength(2000)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Required]
        [Column("id_instructor")]
        public int IdInstructor { get; set; }

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relaciones
        [ForeignKey("IdInstructor")]
        [JsonIgnore]
        public User? Instructor { get; set; }

        [JsonIgnore]
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}