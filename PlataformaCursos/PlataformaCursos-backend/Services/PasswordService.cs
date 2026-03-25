using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace PlataformaCursos_backend.Services
{
    public class PasswordService : IPasswordService
    {
        /// <summary>
        /// Genera un hash seguro de la contraseña usando PBKDF2
        /// </summary>
        public string HashPassword(string password)
        {
            // Generar salt aleatorio de 128 bits (16 bytes)
            byte[] salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Generar hash con PBKDF2
            string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8));

            // Formato: salt:hash
            return $"{Convert.ToBase64String(salt)}:{hashed}";
        }

        /// <summary>
        /// Verifica si la contraseña ingresada coincide con el hash almacenado
        /// </summary>
        public bool VerifyPassword(string enteredPassword, string storedHash)
        {
            try
            {
                // Extraer salt y hash del formato almacenado
                var parts = storedHash.Split(':');
                if (parts.Length != 2) return false;

                var salt = Convert.FromBase64String(parts[0]);
                var hash = parts[1];

                // Generar hash con el mismo salt y comparar
                string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                    password: enteredPassword,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 256 / 8));

                return hash == hashed;
            }
            catch
            {
                return false;
            }
        }
    }
}