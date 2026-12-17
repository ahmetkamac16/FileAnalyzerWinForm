using DocumentFormat.OpenXml.Presentation;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;
using System.Text;

namespace FileAnalyzer.Core.Analysis
{
    public class DocumentAnalysisService
    {
        private readonly DocumentTextReader _textReader;
        private readonly TextAnalyzer _textAnalyzer;
        private readonly PunctuationAnalyzer _punctuationAnalyzer;

        public DocumentAnalysisService(
            DocumentTextReader textReader,
            TextAnalyzer textAnalyzer,
            PunctuationAnalyzer punctuationAnalyzer)
        {
            _textReader = textReader;
            _textAnalyzer = textAnalyzer;
            _punctuationAnalyzer = punctuationAnalyzer;
        }

        public AnalysisResult Analyze(string filePath, IProgress<AnalysisStage>? progress = null)
        {
            progress?.Report(AnalysisStage.Reading);
            string text = _textReader.ReadText(filePath);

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