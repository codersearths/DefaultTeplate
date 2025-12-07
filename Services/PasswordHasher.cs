using WebApplication1.Interfacess;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace WebApplication1.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly string _salt;
        private readonly string _deafaultSalt = "AbCdEfGhiJk007";
        private const int HashSize = 32; // size in bytes
        private const int Iterations = 10000; // number of iterations

        public PasswordHasher(IConfiguration configuration)
        {
            _salt = configuration["PasswordSalt"]
                ?? _deafaultSalt;
        }

        public string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            // Convert salt from string to bytes
            byte[] saltBytes = Encoding.UTF8.GetBytes(_salt);

            // Generate hash
            byte[] hashBytes = GenerateHash(password, saltBytes);

            // Convert to base64 string for storage
            return Convert.ToBase64String(hashBytes);
        }

        public bool VerifyPassword(string password, string hashedPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(password))
                    throw new ArgumentNullException(nameof(password));

                if (string.IsNullOrEmpty(hashedPassword))
                    throw new ArgumentNullException(nameof(hashedPassword));

                // Convert salt from string to bytes
                byte[] saltBytes = Encoding.UTF8.GetBytes(_salt);

                // Convert stored hash from base64
                byte[] storedHashBytes = Convert.FromBase64String(hashedPassword);

                // Generate hash with the same salt
                byte[] computedHashBytes = GenerateHash(password, saltBytes);

                // Compare hashes
                return SlowEquals(storedHashBytes, computedHashBytes);
            }
            catch
            {
                return false;
            }
        }

        private byte[] GenerateHash(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }

        // Constant-time comparison to prevent timing attacks
        private bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                diff |= (uint)(a[i] ^ b[i]);
            }
            return diff == 0;
        }

        public bool VerifyHashedPassword(string Password, string hashedPassword)
        {
            throw new NotImplementedException();
        }
    }
}
