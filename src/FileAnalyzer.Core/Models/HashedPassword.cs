namespace FileAnalyzer.Core.Models
{
    public sealed record HashedPassword(string Hash, string Salt, int Iterations);
}