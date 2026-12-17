using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Readers;

namespace FileAnalyzer.Core.TextComparison
{
    public class TextComparisonService
    {
        private readonly DocumentTextReader _textReader;
        private readonly TextDiffer _differ;

        public TextComparisonService(DocumentTextReader textReader, TextDiffer differ)
        {
            _textReader = textReader;
            _differ = differ;
        }

        public LoadedDocument Load(ComparisonSide side, string filePath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            try
            {
                return new LoadedDocument(filePath, _textReader.ReadText(filePath));
            }
            catch (FileAnalyzerException ex)
            {
                throw new TextComparisonException(side, filePath, ex);
            }
        }

        public TextComparisonResult Compare(LoadedDocument left, LoadedDocument right)
        {
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);

            if (!AreSameFileType(left.FilePath, right.FilePath))
            {
                throw new FileTypeMismatchException(left.Extension, right.Extension);
            }

            return _differ.Compare(left.Text, right.Text);
        }

        public static bool AreSameFileType(string leftPath, string rightPath) =>
            string.Equals(Path.GetExtension(leftPath), Path.GetExtension(rightPath), StringComparison.OrdinalIgnoreCase);
    }
}