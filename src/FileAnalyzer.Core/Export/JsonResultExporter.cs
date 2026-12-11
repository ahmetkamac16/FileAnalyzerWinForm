using System.Text.Encodings.Web;
using System.Text.Json;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public class JsonResultExporter : ResultExporterBase
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public override string FormatName => "JSON";
        public override string FileExtension => ".json";

        protected override void WriteFile(AnalysisResult result, string filepath)
        {
            var model = new ExportModel(
                Path.GetFileName(result.FilePath),
                result.FilePath,
                DateTime.Now,
                result.Words.TotalWordCount,
                result.Words.DistinctWordCount,
                result.TotalPunctuationCount,
                result.Words.Frequencies,
                result.Punctuation);

            File.WriteAllText(filepath, JsonSerializer.Serialize(model, SerializerOptions));
        }

        private sealed record ExportModel(
            string FileName,
            string FilePath,
            DateTime AnalyzedAt,
            int TotalWordCount,
            int DistinctWordCount,
            int TotalPunctuationCount,
            IReadOnlyList<WordFrequency> Words,
            IReadOnlyList<PunctuationCount> Punctuation);
    }
}