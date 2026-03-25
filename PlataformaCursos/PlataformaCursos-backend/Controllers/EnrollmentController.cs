using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PlataformaCursos_backend.Data;
using PlataformaCursos_backend.DTOs;


namespace PlataformaCursos_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EnrollmentsController> _logger;

        public EnrollmentsController(ApplicationDbContext context, ILogger<EnrollmentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyEnrolledCourses()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");

                var enrollments = await _context.Enrollments
                    .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                    .Where(e => e.IdUsuario == userId)
                    .Select(e => new
                    {
                        e.IdInscripcion,
                        e.FechaInscripcion,
                        Course = new CourseDto
                        {
                            IdCurso = e.Course!.IdCurso,
                            Titulo = e.Course.Titulo,
                            Descripcion = e.Course.Descripcion,
                            IdInstructor = e.Course.IdInstructor,
                            InstructorNombre = e.Course.Instructor != null ? e.Course.Instructor.Nombre : null
                        }
                    })
                    .ToListAsync();

                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cursos inscritos");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("enroll")]
        public async Task<IActionResult> EnrollInCourse([FromBody] int courseId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");

                // Verificar si el curso existe
                var course = await _context.Courses.FindAsync(courseId);
                if (course == null)
                {
                    return NotFound(new { message = "Curso no encontrado" });
                }

                // Verificar si ya está inscrito
                var alreadyEnrolled = await _context.Enrollments
                    .AnyAsync(e => e.IdUsuario == userId && e.IdCurso == courseId);

                if (alreadyEnrolled)
                {
                    return BadRequest(new { message = "Ya estás inscrito en este curso" });
                }

                var enrollment = new Models.Enrollment
                {
                    IdUsuario = userId,
                    IdCurso = courseId,
                    FechaInscripcion = DateTime.UtcNow
                };

                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Inscripción exitosa" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al inscribirse en curso {courseId}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpDelete("{enrollmentId}")]
        public async Task<IActionResult> UnenrollFromCourse(int enrollmentId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");

                var enrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e => e.IdInscripcion == enrollmentId && e.IdUsuario == userId);

                if (enrollment == null)
                {
                    return NotFound(new { message = "Inscripción no encontrada" });
                }

                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Desinscripción exitosa" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al desinscribirse de {enrollmentId}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }
}