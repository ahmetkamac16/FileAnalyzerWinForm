namespace FileAnalyzer.Core.TextComparison
{
    public sealed record LoadedDocument(string FilePath, string Text)
    {
        public string Extension => Path.GetExtension(FilePath);
    }
}