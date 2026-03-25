namespace PlataformaCursos_backend.DTOs
{
    public class UserInfoDto
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int IdRol { get; set; }
    }
}
