using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;

namespace FileAnalyzer.WinForms.Logging
{
    public static class LoggingSetup
    {
        private const string OutputTemplate =
            "[{Timestamp:yyyy-MM-dd HH:mm:ss}] {LevelName:l} - {Message:lj}{NewLine}{Exception}";
        private const string RetentionDaysKey = "FileAnalyzer:LogRetentionDays";
        private const int DefaultRetentionDays = 30;

        public static ILogger CreateLogger(string baseDirectory)
        {
            string logFilePath = Path.Combine(baseDirectory, "Logs", "log-.txt");
            int retentionDays = ReadRetentionDays(baseDirectory);

            return new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .Enrich.With<LevelNameEnricher>()
                .WriteTo.File(
                    logFilePath,
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: OutputTemplate,
                    retainedFileCountLimit: null,
                    retainedFileTimeLimit: TimeSpan.FromDays(retentionDays))
                .CreateLogger();
        }

        private static int ReadRetentionDays(string baseDirectory)
        {
            try
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(baseDirectory)
                    .AddJsonFile("appsettings.json", optional: true)
                    .Build();

                int days = configuration.GetValue(RetentionDaysKey, DefaultRetentionDays);
                return days > 0 ? days : DefaultRetentionDays;
            }
            catch (Exception ex) when (ex is FormatException
                                       || ex is InvalidDataException
                                       || ex is InvalidOperationException)
            {
                return DefaultRetentionDays;
            }
        }
    }
}