using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public static class ExportFileName
    {
        public static string Create(AnalysisResult result) =>
            $"{Path.GetFileNameWithoutExtension(result.FilePath)}_{DateTime.Now:yyyyMMdd_HHmmss}";
    }
}