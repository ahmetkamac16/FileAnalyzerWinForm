using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Authentication
{
    public class TxtUserRepository : IUserRepository
    {
        private const char Separator = '|';
        private readonly string _filePath;

        public TxtUserRepository(string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
            _filePath = filePath;
        }

        public User? GetByUsername(string username)
        {
            if (!File.Exists(_filePath))
            {
                return null;
            }

            try
            {
                foreach (string line in File.ReadLines(_filePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    User user = ParseLine(line);

                    if (string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase))
                    {
                        return user;
                    }
                }

                return null;
            }
            catch (Exception ex) when (IsStorageError(ex))
            {
                throw new UserStoreException(_filePath, ex);
            }
        }

        public void Add(User user)
        {
            string line = string.Join(Separator, user.Username, user.HashIterations, user.Salt, user.PasswordHash);

            try
            {
                string? folder = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
            catch (Exception ex) when (IsStorageError(ex))
            {
                throw new UserStoreException(_filePath, ex);
            }
        }

        private User ParseLine(string line)
        {
            string[] parts = line.Split(Separator);

            if (parts.Length != 4 ||
                !int.TryParse(parts[1], out int iterations) ||
                iterations <= 0 ||
                parts.Any(string.IsNullOrWhiteSpace))
            {
                throw new UserStoreException(_filePath, "A user record has an invalid format.");
            }

            return new User(parts[0], parts[3], parts[2], iterations);
        }

        private static bool IsStorageError(Exception ex) =>
            ex is IOException || ex is UnauthorizedAccessException;
    }
}