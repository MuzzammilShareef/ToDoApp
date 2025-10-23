using System;
using System.Security.Cryptography;
using System.Text;

namespace ToDoApp.Services
{
    public static class PasswordHashHandler
    {
        // Hashes a plain text password using PBKDF2 and returns a formatted hash string
        // Format: {iterations}.{salt}.{hash} (all base64 encoded)
        public static string HashPassword(string password, int iterations = 10000, int saltSize = 16, int hashSize = 32)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Value cannot be null or whitespace.", nameof(password));

            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] salt = new byte[saltSize];
                rng.GetBytes(salt);

                using (var rfc2898 = new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    byte[] hash = rfc2898.GetBytes(hashSize);
                    return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
                }
            }
        }

        // Verifies the plain text password against the stored hashed password
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hashedPassword))
                return false;

            try
            {
                var parts = hashedPassword.Split('.');
                if (parts.Length != 3)
                    return false;

                int iterations = Convert.ToInt32(parts[0]);
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] storedHash = Convert.FromBase64String(parts[2]);

                using (var rfc2898 = new Rfc2898DeriveBytes(password, salt, iterations))
                {
                    byte[] computedHash = rfc2898.GetBytes(storedHash.Length);
                    return AreHashesEqual(computedHash, storedHash);
                }
            }
            catch
            {
                return false;
            }
        }

        // Compares two hashes in length-constant time to prevent timing attacks
        private static bool AreHashesEqual(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }
    }
}
