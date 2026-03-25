namespace PlataformaCursos_backend.Services
{
    public interface IPasswordService
    {
        /// <summary>
        /// Genera un hash seguro de la contraseña
        /// </summary>
        /// <param name="password">Contraseña en texto plano</param>
        /// <returns>Hash de la contraseña con salt incluido</returns>
        string HashPassword(string password);

        /// <summary>
        /// Verifica si una contraseña coincide con su hash almacenado
        /// </summary>
        /// <param name="enteredPassword">Contraseña ingresada</param>
        /// <param name="storedHash">Hash almacenado en la base de datos</param>
        /// <returns>True si la contraseña es correcta</returns>
        bool VerifyPassword(string enteredPassword, string storedHash);
    }
}