using DocumentFormat.OpenXml.Presentation;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using System.Globalization;

namespace FileAnalyzer.Core.Analysis
{
    public class BatchAnalysisService
    {
        private static readonly StringComparer TurkishComparer =
            StringComparer.Create(new CultureInfo("tr-TR"), ignoreCase: false);

        private readonly DocumentAnalysisService _analysisService;

        public BatchAnalysisService(DocumentAnalysisService analysisService)
        {
            _analysisService = analysisService;
        }

        public BatchAnalysisResult Analyze(IEnumerable<string> filePaths, IProgress<BatchProgress>? progress = null)
        {
            List<string> paths = filePaths.ToList();
            var results = new List<AnalysisResult>();
            var skipped = new List<SkippedDocument>();

            for (int index = 0; index < paths.Count; index++)
            {
                string filePath = paths[index];
                progress?.Report(new BatchProgress(index, paths.Count, filePath));

                try
                {
                    results.Add(_analysisService.Analyze(filePath));
                }
                catch (FileAnalyzerException ex)
                {
                    skipped.Add(new SkippedDocument(filePath, ex));
                }
            }

            progress?.Report(new BatchProgress(paths.Count, paths.Count, null));

            var combinedFrequencies = results
                .SelectMany(result => result.Words.Frequencies)
                .GroupBy(frequency => frequency.Word)
                .Select(group => new WordFrequency(group.Key, group.Sum(frequency => frequency.Count)))
                .OrderByDescending(frequency => frequency.Count)
                .ThenBy(frequency => frequency.Word, TurkishComparer)
                .ToList();

            var combinedPunctuation = results
                .SelectMany(result => result.Punctuation)
                .GroupBy(mark => mark.Mark)
                .Select(group => new PunctuationCount(group.Key, group.Sum(mark => mark.Count)))
                .OrderByDescending(mark => mark.Count)
                .ThenBy(mark => mark.Mark)
                .ToList();

            return new BatchAnalysisResult(results, skipped, combinedFrequencies, combinedPunctuation);
        }
    }
}