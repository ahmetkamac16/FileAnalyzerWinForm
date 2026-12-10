using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Readers
{
    public class FileReaderFactory
    {
        private readonly IReadOnlyList<IFileReader> _readers;

        public FileReaderFactory(IEnumerable<IFileReader> readers)
        {
            _readers = readers
                .OrderBy(reader => reader.SupportedExtension, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public IEnumerable<string> SupportedExtensions =>
            _readers.Select(reader => reader.SupportedExtension);

        public bool IsSupported(string filePath) => FindReader(filePath) != null;

        public IFileReader GetReader(string filePath)
        {
            return FindReader(filePath)
                ?? throw new UnsupportedFileTypeException(Path.GetExtension(filePath));
        }

        private IFileReader? FindReader(string filePath)
        {
            string extension = Path.GetExtension(filePath);

            return _readers.FirstOrDefault(reader =>
                string.Equals(reader.SupportedExtension, extension, StringComparison.OrdinalIgnoreCase));
        }
    }
}