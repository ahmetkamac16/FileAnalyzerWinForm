namespace FileAnalyzer.Core.TextComparison
{
    public sealed record DiffLine(
        int? Number,
        DiffLineType Type,
        string Text,
        IReadOnlyList<DiffSegment> Segments);
}