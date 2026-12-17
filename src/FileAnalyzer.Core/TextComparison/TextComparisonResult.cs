namespace FileAnalyzer.Core.TextComparison
{
    public sealed record TextComparisonResult(
        IReadOnlyList<DiffLine> LeftLines,
        IReadOnlyList<DiffLine> RightLines,
        double Similarity)
    {
        public int DeletedLineCount => LeftLines.Count(line => line.Type == DiffLineType.Deleted);

        public int InsertedLineCount => RightLines.Count(line => line.Type == DiffLineType.Inserted);

        public int ModifiedLineCount => LeftLines.Count(line => line.Type == DiffLineType.Modified);

        public bool HasDifferences => DeletedLineCount + InsertedLineCount + ModifiedLineCount > 0;
    }
}