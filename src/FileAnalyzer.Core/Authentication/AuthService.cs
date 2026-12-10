using System.Text.RegularExpressions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Authentication
{
    public class AuthService
    {
        private const int MinPasswordLength = 8;

        private static readonly Regex UsernamePattern =
            new Regex(@"^[a-zA-Z0-9_]{3,30}$", RegexOptions.Compiled);

        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher _passwordHasher;

        public AuthService(IUserRepository userRepository, PasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public AuthResult Register(string username, string password)
        {
            AuthResult? validationError = ValidateRegistration(username, password);
            if (validationError != null)
            {
                return validationError;
            }

            string name = username.Trim();

            if (_userRepository.GetByUsername(name) != null)
            {
                return AuthResult.Fail("Username already exists.");
            }

            HashedPassword hashed = _passwordHasher.Hash(password);
            _userRepository.Add(new User(name, hashed.Hash, hashed.Salt, hashed.Iterations));

            return AuthResult.Ok("Account created successfully.", name);
        }

        public AuthResult Login(string username, string password)
        {
            AuthResult? validationError = ValidateCredentials(username, password);
            if (validationError != null)
            {
                return validationError;
            }

            User? user = _userRepository.GetByUsername(username.Trim());

            if (user == null ||
                !_passwordHasher.Verify(password, user.PasswordHash, user.Salt, user.HashIterations))
            {
                return AuthResult.Fail("Invalid username or password.");
            }

            return AuthResult.Ok("Login successful.", user.Username);
        }

        private static AuthResult? ValidateCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return AuthResult.Fail("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return AuthResult.Fail("Password is required.");
            }

            return null;
        }

        private static AuthResult? ValidateRegistration(string username, string password)
        {
            AuthResult? credentialsError = ValidateCredentials(username, password);
            if (credentialsError != null)
            {
                return credentialsError;
            }

            if (password.Length < MinPasswordLength)
            {
                return AuthResult.Fail($"Password must be at least {MinPasswordLength} characters.");
            }

            if (!UsernamePattern.IsMatch(username.Trim()))
            {
                return AuthResult.Fail(
                    "Username must be 3-30 characters and contain only letters, numbers or underscores.");
            }

            return null;
        }
    }
}