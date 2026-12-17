using System.Text;
using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Readers
{
    public class DocumentTextReader
    {
        private readonly FileReaderFactory _readerFactory;

        public DocumentTextReader(FileReaderFactory readerFactory)
        {
            _readerFactory = readerFactory;
        }

        public string ReadText(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new DocumentNotFoundException(filePath);
            }

            IFileReader reader = _readerFactory.GetReader(filePath);
            string text;

            try
            {
                text = reader.ReadText(filePath);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
            {
                throw new DocumentNotFoundException(filePath, ex);
            }
            catch (Exception ex)
            {
                throw new FileReadException(filePath, ex);
            }

            return Normalize(text);
        }

        private static string Normalize(string text) =>
            text.Normalize(NormalizationForm.FormC).ReplaceLineEndings("\n");
    }
}