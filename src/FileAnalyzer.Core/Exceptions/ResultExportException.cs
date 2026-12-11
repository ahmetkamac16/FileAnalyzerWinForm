namespace FileAnalyzer.Core.Exceptions
{
    public class ResultExportException : FileAnalyzerException
    {
        public string TargetPath { get; }

        public ResultExportException(string targetPath, Exception innerException)
            : base($"The result could not be exported to: {targetPath}", innerException)
        {
            TargetPath = targetPath;
        }
    }
}