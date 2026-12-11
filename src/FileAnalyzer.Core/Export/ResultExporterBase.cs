using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public abstract class ResultExporterBase : IResultExporter
    {
        public abstract string FormatName { get; }
        public abstract string FileExtension { get; }

        public string Export(AnalysisResult result, string outputFolder)
        {
            string filePath = Path.Combine(outputFolder, ExportFileName.Create(result) + FileExtension);
            ExportToFile(result, filePath);
            return filePath;
        }

        public void ExportToFile(AnalysisResult result, string filePath)
        {
            try
            {
                string? folder = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                WriteFile(result, filePath);
            }
            catch (Exception ex) when (ex is IOException
                                       || ex is UnauthorizedAccessException
                                       || ex is ArgumentException
                                       || ex is NotSupportedException)
            {
                throw new ResultExportException(filePath, ex);
            }
        }

        protected abstract void WriteFile(AnalysisResult result, string filePath);
    }
}