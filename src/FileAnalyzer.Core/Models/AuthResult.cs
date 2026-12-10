namespace FileAnalyzer.Core.Models
{
    public sealed record AuthResult(bool Success, string Message, string? Username = null)
    {
        public static AuthResult Ok(string message, string? username = null) => new(true, message, username);

        public static AuthResult Fail(string message) => new(false, message);
    }
}