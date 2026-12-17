namespace FileAnalyzer.Core.Analysis
{
    public sealed record BatchProgress(int Completed, int Total, string? CurrentFilePath);
}