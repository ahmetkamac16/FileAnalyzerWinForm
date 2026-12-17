using System.Text.Encodings.Web;
using System.Text.Json;
using FileAnalyzer.Core.Options;

namespace FileAnalyzer.WinForms.Settings
{
    public class UserSettingsStore
    {
        public const string FileName = "usersettings.json";

        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly string _filePath;

        public UserSettingsStore(string filePath)
        {
            _filePath = filePath;
        }
        public void SaveDocumentsFolder(string documentsFolder)
        {
            var settings = new Dictionary<string, Dictionary<string, string>>
            {
                [FileAnalyzerOptions.SectionName] = new()
                {
                    [nameof(FileAnalyzerOptions.DocumentsFolder)] = documentsFolder
                }
            };

            File.WriteAllText(_filePath, JsonSerializer.Serialize(settings, SerializerOptions));
        }
    }
}