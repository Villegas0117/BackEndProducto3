namespace PlataformaCursos_backend.DTOs
{
    public class CourseDto
    {
        public int? IdCurso { get; set; }
        public string Titulo { get; set; } = null!;
        public string? Descripcion { get; set; }
        public int IdInstructor { get; set; }
        public string? InstructorNombre { get; set; }
    }
}
