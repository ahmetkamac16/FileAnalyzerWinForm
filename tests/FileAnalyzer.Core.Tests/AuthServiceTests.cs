using FileAnalyzer.Core.Authentication;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class AuthServiceTests
{
    private readonly InMemoryUserRepository _repository = new();
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _authService = new AuthService(_repository, new PasswordHasher());
    }

    [Fact]
    public void Register_ValidInput_StoresHashedPassword()
    {
        AuthResult result = _authService.Register("ahmet", "Secret123!");

        Assert.True(result.Success);
        User stored = Assert.Single(_repository.Users);
        Assert.Equal("ahmet", stored.Username);
        Assert.NotEqual("Secret123!", stored.PasswordHash);
    }

    [Fact]
    public void Register_TrimsUsername()
    {
        _authService.Register("  ahmet  ", "Secret123!");

        Assert.Equal("ahmet", Assert.Single(_repository.Users).Username);
    }

    [Fact]
    public void Register_ExistingUsernameWithDifferentCase_Fails()
    {
        _authService.Register("ahmet", "Secret123!");

        AuthResult result = _authService.Register("AHMET", "Another123!");

        Assert.False(result.Success);
        Assert.Equal("Username already exists.", result.Message);
        Assert.Single(_repository.Users);
    }

    [Theory]
    [InlineData("", "Secret123!", "Username is required.")]
    [InlineData("ahmet", "", "Password is required.")]
    [InlineData("ahmet", "short", "Password must be at least 8 characters.")]
    [InlineData("ab", "Secret123!", "Username must be 3-30 characters and contain only letters, numbers or underscores.")]
    [InlineData("ahmet kamac", "Secret123!", "Username must be 3-30 characters and contain only letters, numbers or underscores.")]
    [InlineData("ahmet|admin", "Secret123!", "Username must be 3-30 characters and contain only letters, numbers or underscores.")]
    public void Register_InvalidInput_FailsWithoutStoringUser(string username, string password, string expectedMessage)
    {
        AuthResult result = _authService.Register(username, password);

        Assert.False(result.Success);
        Assert.Equal(expectedMessage, result.Message);
        Assert.Empty(_repository.Users);
    }

    [Fact]
    public void Login_CorrectCredentials_ReturnsStoredUsername()
    {
        _authService.Register("ahmet", "Secret123!");

        AuthResult result = _authService.Login("AHMET", "Secret123!");

        Assert.True(result.Success);
        Assert.Equal("ahmet", result.Username);
    }

    [Fact]
    public void Login_WrongPassword_FailsWithGenericMessage()
    {
        _authService.Register("ahmet", "Secret123!");

        AuthResult result = _authService.Login("ahmet", "Wrong123!");

        Assert.False(result.Success);
        Assert.Equal("Invalid username or password.", result.Message);
    }

    [Fact]
    public void Login_UnknownUser_FailsWithSameGenericMessage()
    {
        AuthResult result = _authService.Login("nobody", "Secret123!");

        Assert.False(result.Success);
        Assert.Equal("Invalid username or password.", result.Message);
    }

    private sealed class InMemoryUserRepository : IUserRepository
    {
        private readonly Dictionary<string, User> _users = new(StringComparer.OrdinalIgnoreCase);

        public IReadOnlyCollection<User> Users => _users.Values;

        public User? GetByUsername(string username) => _users.GetValueOrDefault(username);

        public void Add(User user) => _users.Add(user.Username, user);
    }
}