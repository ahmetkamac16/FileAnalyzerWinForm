using System.Security.Cryptography;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Authentication
{
    public class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600_000;

        public HashedPassword Hash(string password)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            return new HashedPassword(Convert.ToBase64String(hash), Convert.ToBase64String(salt), Iterations);
        }

        public bool Verify(string password, string passwordHash, string salt, int iterations)
        {
            if (string.IsNullOrEmpty(password) || iterations < Iterations)
            {
                return false;
            }

            byte[] saltBytes = new byte[SaltSize];
            byte[] storedHash = new byte[HashSize];

            if (!Convert.TryFromBase64String(salt, saltBytes, out int saltLength) || saltLength != SaltSize ||
                !Convert.TryFromBase64String(passwordHash, storedHash, out int hashLength) || hashLength != HashSize)
            {
                return false;
            }

            byte[] computedHash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, iterations, HashAlgorithmName.SHA256, HashSize);

            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
    }
}