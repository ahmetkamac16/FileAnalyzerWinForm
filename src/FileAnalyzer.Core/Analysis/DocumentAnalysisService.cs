using DocumentFormat.OpenXml.Presentation;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;
using System.Text;

namespace FileAnalyzer.Core.Analysis
{
    public class DocumentAnalysisService
    {
        private readonly FileReaderFactory _readerFactory;
        private readonly TextAnalyzer _textAnalyzer;
        private readonly PunctuationAnalyzer _punctuationAnalyzer;

        public DocumentAnalysisService(
            FileReaderFactory readerFactory,
            TextAnalyzer textAnalyzer,
            PunctuationAnalyzer punctuationAnalyzer)
        {
            _readerFactory = readerFactory;
            _textAnalyzer = textAnalyzer;
            _punctuationAnalyzer = punctuationAnalyzer;
        }

        public AnalysisResult Analyze(string filePath, IProgress<AnalysisStage>? progress = null)
        {
            if (!File.Exists(filePath))
            {
                throw new DocumentNotFoundException(filePath);
            }

            IFileReader reader = _readerFactory.GetReader(filePath);

            progress?.Report(AnalysisStage.Reading);
            string text = ReadText(reader, filePath);

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new EmptyDocumentException(filePath);
            }

            progress?.Report(AnalysisStage.AnalyzingWords);
            WordAnalysisResult words = _textAnalyzer.Analyze(text);

            progress?.Report(AnalysisStage.AnalyzingPunctuation);
            IReadOnlyList<PunctuationCount> punctuation = _punctuationAnalyzer.Analyze(text);

            progress?.Report(AnalysisStage.Completed);
            return new AnalysisResult(filePath, words, punctuation);
        }

        private static string ReadText(IFileReader reader, string filePath)
        {
            try
            {
                return reader.ReadText(filePath).Normalize(NormalizationForm.FormC);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is DirectoryNotFoundException)
            {
                throw new DocumentNotFoundException(filePath, ex);
            }
            catch (Exception ex)
            {
                throw new FileReadException(filePath, ex);
            }
        }
    }
}