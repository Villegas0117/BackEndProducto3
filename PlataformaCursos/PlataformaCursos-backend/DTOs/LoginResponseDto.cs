namespace PlataformaCursos_backend.DTOs
{
    public class LoginResponseDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Token { get; set; } = null!;
        public UserInfoDto User { get; set; } = null!;
    }
}
