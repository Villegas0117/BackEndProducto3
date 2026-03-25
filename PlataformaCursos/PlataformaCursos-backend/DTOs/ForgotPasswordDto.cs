using System.ComponentModel.DataAnnotations;

namespace PlataformaCursos_backend.DTOs
{
    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato del email no es válido")]
        public string Email { get; set; } = null!;
    }
}