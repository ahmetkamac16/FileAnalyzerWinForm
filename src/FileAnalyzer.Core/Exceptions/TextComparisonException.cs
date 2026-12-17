using FileAnalyzer.Core.TextComparison;

namespace FileAnalyzer.Core.Exceptions
{
    public class TextComparisonException : FileAnalyzerException
    {
        public ComparisonSide Side { get; }

        public string FilePath { get; }

        public TextComparisonException(ComparisonSide side, string filePath, FileAnalyzerException innerException)
            : base($"The {side.ToString().ToLowerInvariant()} file could not be read: {filePath}", innerException)
        {
            Side = side;
            FilePath = filePath;
        }
    }
}