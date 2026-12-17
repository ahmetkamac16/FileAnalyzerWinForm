namespace FileAnalyzer.Core.Exceptions
{
    public class FileTypeMismatchException : FileAnalyzerException
    {
        public string LeftExtension { get; }

        public string RightExtension { get; }

        public FileTypeMismatchException(string leftExtension, string rightExtension)
            : base($"Files of different types cannot be compared: {leftExtension} and {rightExtension}")
        {
            LeftExtension = leftExtension;
            RightExtension = rightExtension;
        }
    }
}
