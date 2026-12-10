namespace FileAnalyzer.WinForms.Presentation
{
    public sealed record FileTypeOption(string DisplayName, IReadOnlyList<string> Extensions)
    {
        public override string ToString() => DisplayName;

        public string ToFileDialogFilter()
        {
            string patterns = string.Join(";", Extensions.Select(extension => $"*{extension}"));
            string description = Extensions.Count == 1
                ? $"{DisplayName.TrimStart('.').ToUpperInvariant()} files"
                : "Supported files";

            return $"{description} ({patterns})|{patterns}";
        }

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