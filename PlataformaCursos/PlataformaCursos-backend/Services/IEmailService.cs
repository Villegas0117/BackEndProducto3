namespace PlataformaCursos_backend.Services
{
    public interface IEmailService
    {
        /// <summary>
        /// Envía un correo para recuperación de contraseña
        /// </summary>
        /// <param name="toEmail">Correo del destinatario</param>
        /// <param name="resetToken">Token único para restablecer contraseña</param>
        /// <returns>True si se envió correctamente, False en caso contrario</returns>
        Task<bool> SendPasswordResetEmail(string toEmail, string resetToken);
    }
}
