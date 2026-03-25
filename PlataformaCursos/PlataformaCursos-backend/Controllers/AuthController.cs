using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaCursos_backend.Data;
using PlataformaCursos_backend.DTOs;
using PlataformaCursos_backend.Models;
using PlataformaCursos_backend.Services;

namespace PlataformaCursos_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;
        private readonly IEmailService _emailService;
        private readonly IPasswordService _passwordService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ApplicationDbContext context,
            AuthService authService,
            IEmailService emailService,
            IPasswordService passwordService,
            ILogger<AuthController> logger)
        {
            _context = context;
            _authService = authService;
            _emailService = emailService;
            _passwordService = passwordService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                _logger.LogInformation($"Intento de registro para email: {registerDto.Email}");

                // Validaciones
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (registerDto.Password != registerDto.ConfirmPassword)
                {
                    return BadRequest(new { message = "Las contraseñas no coinciden" });
                }

                // Verificar si el usuario ya existe
                if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
                {
                    return BadRequest(new { message = "El correo electrónico ya está registrado" });
                }

                // Crear el hash de la contraseña
                string hashedPassword = _passwordService.HashPassword(registerDto.Password);

                // Obtener rol de estudiante (id_rol = 3)
                var studentRole = await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == "estudiante");
                if (studentRole == null)
                {
                    return StatusCode(500, new { message = "Error de configuración: Rol de estudiante no encontrado" });
                }

                var user = new User
                {
                    Nombre = registerDto.Nombre,
                    Email = registerDto.Email,
                    Password = hashedPassword,
                    IdRol = studentRole.IdRol,
                    FechaRegistro = DateTime.UtcNow
                    // IsActive eliminado - no existe en el modelo
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Usuario registrado exitosamente: {user.Email}");
                return Ok(new { message = "Usuario registrado exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error en registro para {registerDto.Email}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            try
            {
                _logger.LogInformation($"Intento de login para email: {loginDto.Email}");

                var user = await _context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);
                // IsActive eliminado - no existe en el modelo

                if (user == null)
                {
                    _logger.LogWarning($"Login fallido - Usuario no encontrado: {loginDto.Email}");
                    return Unauthorized(new { message = "Credenciales inválidas" });
                }

                // Verificar la contraseña
                if (!_passwordService.VerifyPassword(loginDto.Password, user.Password))
                {
                    _logger.LogWarning($"Login fallido - Contraseña incorrecta: {loginDto.Email}");
                    return Unauthorized(new { message = "Credenciales inválidas" });
                }

                // LastLogin eliminado - no existe en el modelo
                // user.LastLogin = DateTime.UtcNow;
                // await _context.SaveChangesAsync();

                // Generar el token JWT
                var token = _authService.GenerateJwtToken(user, user.Role);

                var response = new LoginResponseDto
                {
                    Token = token,
                    User = new UserInfoDto
                    {
                        IdUsuario = user.IdUsuario,
                        Nombre = user.Nombre,
                        Email = user.Email,
                        Role = user.Role?.Nombre ?? "estudiante",
                        IdRol = user.IdRol
                    }
                };

                _logger.LogInformation($"Login exitoso para: {user.Email}");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error en login para {loginDto.Email}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                _logger.LogInformation($"Solicitud de recuperación para: {forgotPasswordDto.Email}");

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == forgotPasswordDto.Email);
                // IsActive eliminado - no existe en el modelo

                if (user == null)
                {
                    // Por seguridad, no revelar si el usuario existe o no
                    return Ok(new { message = "Si el correo existe, recibirás un enlace de recuperación" });
                }

                // Generar token único
                var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
                var expirationTime = DateTime.UtcNow.AddHours(1);

                var passwordRecovery = new PasswordRecovery
                {
                    IdUsuario = user.IdUsuario,
                    Token = token,
                    FechaExpiracion = expirationTime,
                    Usado = false
                };

                _context.PasswordRecoveries.Add(passwordRecovery);
                await _context.SaveChangesAsync();

                // Enviar correo
                var emailSent = await _emailService.SendPasswordResetEmail(user.Email, token);

                if (!emailSent)
                {
                    _logger.LogWarning($"Error al enviar correo de recuperación a: {user.Email}");
                }

                return Ok(new { message = "Si el correo existe, recibirás un enlace de recuperación" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error en forgot-password para {forgotPasswordDto.Email}");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            try
            {
                _logger.LogInformation($"Intento de restablecimiento de contraseña");

                if (resetPasswordDto.NewPassword != resetPasswordDto.ConfirmNewPassword)
                {
                    return BadRequest(new { message = "Las contraseñas no coinciden" });
                }

                // Buscar token válido
                var recovery = await _context.PasswordRecoveries
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r =>
                        r.Token == resetPasswordDto.Token &&
                        !r.Usado &&
                        r.FechaExpiracion > DateTime.UtcNow);

                if (recovery == null)
                {
                    return BadRequest(new { message = "Token inválido o expirado" });
                }

                // Actualizar contraseña
                recovery.User!.Password = _passwordService.HashPassword(resetPasswordDto.NewPassword);
                recovery.Usado = true;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Contraseña restablecida para: {recovery.User.Email}");
                return Ok(new { message = "Contraseña actualizada exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error en reset-password");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("validate-token")]
        public IActionResult ValidateToken([FromBody] string token)
        {
            var isValid = _authService.ValidateToken(token);
            return Ok(new { isValid });
        }
    }
}