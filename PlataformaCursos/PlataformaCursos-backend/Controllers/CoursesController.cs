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
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(ApplicationDbContext context, ILogger<CoursesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllCourses()
        {
            try
            {
                var courses = await _context.Courses
                    .Include(c => c.Instructor)
                    .Select(c => new CourseDto
                    {
                        IdCurso = c.IdCurso,
                        Titulo = c.Titulo,
                        Descripcion = c.Descripcion,
                        IdInstructor = c.IdInstructor,
                        InstructorNombre = c.Instructor != null ? c.Instructor.Nombre : null
                    })
                    .ToListAsync();

                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener cursos");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseById(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Instructor)
                    .Where(c => c.IdCurso == id)
                    .Select(c => new CourseDto
                    {
                        IdCurso = c.IdCurso,
                        Titulo = c.Titulo,
                        Descripcion = c.Descripcion,
                        IdInstructor = c.IdInstructor,
                        InstructorNombre = c.Instructor != null ? c.Instructor.Nombre : null
                    })
                    .FirstOrDefaultAsync();

                if (course == null)
                {
                    return NotFound(new { message = "Curso no encontrado" });
                }

                return Ok(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener curso {id}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "administrador,instructor")]
        public async Task<IActionResult> CreateCourse([FromBody] CourseDto courseDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Verificar que el instructor existe
                var instructor = await _context.Users.FindAsync(courseDto.IdInstructor);
                if (instructor == null)
                {
                    return BadRequest(new { message = "Instructor no válido" });
                }

                // Si es instructor, solo puede crear cursos para sí mismo
                if (userRole == "instructor" && courseDto.IdInstructor != userId)
                {
                    return Forbid();
                }

                var course = new Models.Course
                {
                    Titulo = courseDto.Titulo,
                    Descripcion = courseDto.Descripcion,
                    IdInstructor = courseDto.IdInstructor,
                    FechaCreacion = DateTime.UtcNow
                };

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Curso creado exitosamente", id = course.IdCurso });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear curso");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "administrador,instructor")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseDto courseDto)
        {
            try
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null)
                {
                    return NotFound(new { message = "Curso no encontrado" });
                }

                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Si es instructor, solo puede editar sus propios cursos
                if (userRole == "instructor" && course.IdInstructor != userId)
                {
                    return Forbid();
                }

                course.Titulo = courseDto.Titulo;
                course.Descripcion = courseDto.Descripcion;

                await _context.SaveChangesAsync();

                return Ok(new { message = "Curso actualizado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al actualizar curso {id}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "administrador,instructor")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null)
                {
                    return NotFound(new { message = "Curso no encontrado" });
                }

                var userId = int.Parse(User.FindFirst("userId")?.Value ?? "0");
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                // Si es instructor, solo puede eliminar sus propios cursos
                if (userRole == "instructor" && course.IdInstructor != userId)
                {
                    return Forbid();
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Curso eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al eliminar curso {id}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }
}