namespace FileAnalyzer.Core.Models
{
    public sealed record User(string Username, string PasswordHash, string Salt, int HashIterations);
}