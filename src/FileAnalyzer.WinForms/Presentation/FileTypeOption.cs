namespace FileAnalyzer.WinForms.Presentation
{
    public sealed record FileTypeOption(string DisplayName, IReadOnlyList<string> Extensions)
    {
        public override string ToString() => DisplayName;

        public static IReadOnlyList<FileTypeOption> CreateAll(IEnumerable<string> supportedExtensions)
        {
            List<string> extensions = supportedExtensions.ToList();

            var options = new List<FileTypeOption>
            {
                new FileTypeOption("All", extensions)
            };

            options.AddRange(extensions.Select(extension => new FileTypeOption(extension, new[] { extension })));

            return options;
        }
    }
}