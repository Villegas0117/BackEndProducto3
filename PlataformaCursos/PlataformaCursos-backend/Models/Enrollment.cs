using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PlataformaCursos_backend.Models
{
    /// <summary>
    /// Tabla: INSCRIPCIONES
    /// </summary>
    public class Enrollment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_inscripcion")]
        public int IdInscripcion { get; set; }

        [Required]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }

        [Required]
        [Column("id_curso")]
        public int IdCurso { get; set; }

        [Column("fecha_inscripcion")]
        public DateTime FechaInscripcion { get; set; }

        // Relaciones
        [ForeignKey("IdUsuario")]
        [JsonIgnore]
        public User? User { get; set; }

        [ForeignKey("IdCurso")]
        [JsonIgnore]
        public Course? Course { get; set; }
    }
}