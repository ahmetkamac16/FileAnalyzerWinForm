namespace FileAnalyzer.Core.Exceptions
{
    public class UserStoreException : FileAnalyzerException
    {
        public string FilePath { get; }

        public UserStoreException(string filePath, Exception innerException)
            : base($"The user records could not be accessed: {filePath}", innerException)
        {
            FilePath = filePath;
        }

        public UserStoreException(string filePath, string reason)
            : base($"The user records are invalid: {filePath}. {reason}")
        {
            FilePath = filePath;
        }
    }
}