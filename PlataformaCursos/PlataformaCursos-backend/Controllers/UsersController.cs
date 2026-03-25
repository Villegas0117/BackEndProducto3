using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos_backend.DTOs;
using PlataformaCursos_backend.Data;



namespace PlataformaCursos_backend.Controllers



{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "administrador")]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(ApplicationDbContext context, ILogger<UsersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Include(u => u.Role)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        u.Nombre,
                        u.Email,
                        u.FechaRegistro,
                        u.IsActive,
                        u.LastLogin,
                        Role = u.Role != null ? u.Role.Nombre : null
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.Role)
                    .Where(u => u.IdUsuario == id)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        u.Nombre,
                        u.Email,
                        u.FechaRegistro,
                        u.IsActive,
                        u.LastLogin,
                        Role = u.Role != null ? u.Role.Nombre : null,
                        u.IdRol
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return NotFound(new { message = "Usuario no encontrado" });
                }

                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener usuario {id}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, [FromBody] int newRoleId)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound(new { message = "Usuario no encontrado" });
                }

                var roleExists = await _context.Roles.AnyAsync(r => r.IdRol == newRoleId);
                if (!roleExists)
                {
                    return BadRequest(new { message = "Rol no válido" });
                }

                user.IdRol = newRoleId;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Rol actualizado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al actualizar rol del usuario {id}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPut("{id}/toggle-status")]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    return NotFound(new { message = "Usuario no encontrado" });
                }

                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Usuario {(user.IsActive ? "activado" : "desactivado")} exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al cambiar estado del usuario {id}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }
    }
}