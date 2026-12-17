using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Authentication;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Options;
using FileAnalyzer.WinForms.Logging;
using FileAnalyzer.WinForms.Settings;
using FileAnalyzer.WinForms.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;

namespace FileAnalyzer.WinForms
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            Log.Logger = LoggingSetup.CreateLogger(AppContext.BaseDirectory);

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (_, e) => HandleUiThreadException(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, e) => HandleFatalException(e.ExceptionObject as Exception);

            try
            {
                using IHost host = BuildHost(args);
                var logger = host.Services.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Application started.");
                PrepareDocumentsFolder(host.Services, logger);

                RunSessions(host.Services, logger);
                logger.LogInformation("Application finished.");
            }
            catch (OptionsValidationException ex)
            {
                Log.Fatal(ex, "Invalid configuration.");
                ShowError($"The application settings are invalid:\n{ex.Message}\n\nPlease check appsettings.json.",
                    "Configuration Error");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application failed to start.");
                ShowError("The application could not be started. Details were written to the log file.",
                    "Startup Error");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static IHost BuildHost(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory
            });

            builder.Configuration.AddJsonFile(UserSettingsStore.FileName, optional: true, reloadOnChange: false);

            builder.Logging.ClearProviders();
            builder.Services.AddSerilog();
            builder.Services.AddFileAnalyzerCore();

            builder.Services.AddOptions<FileAnalyzerOptions>()
                .Bind(builder.Configuration.GetSection(FileAnalyzerOptions.SectionName))
                .Validate(options => !string.IsNullOrWhiteSpace(options.DocumentsFolder),
                    $"'{FileAnalyzerOptions.SectionName}:DocumentsFolder' must be set in appsettings.json.")
                .Validate(options => !string.IsNullOrWhiteSpace(options.DocumentsFolder),
                    $"'{FileAnalyzerOptions.SectionName}:DocumentsFolder' must be set in appsettings.json or {UserSettingsStore.FileName}.");

            builder.Services.Replace(ServiceDescriptor.Singleton(services =>
            {
                FileAnalyzerOptions options = services.GetRequiredService<IOptions<FileAnalyzerOptions>>().Value;
                IEnumerable<string> stopWords = options.StopWords.Count > 0 ? options.StopWords : StopWords.Default;
                return new TextAnalyzer(stopWords);
            }));

            builder.Services.AddSingleton(services =>
                new DocumentFolderService(services.GetRequiredService<IOptions<FileAnalyzerOptions>>().Value.DocumentsFolder));

            builder.Services.AddSingleton<PasswordHasher>();
            builder.Services.AddSingleton<IUserRepository>(_ =>
                new TxtUserRepository(Path.Combine(AppContext.BaseDirectory, "Users", "users.txt")));
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton(
                new UserSettingsStore(Path.Combine(AppContext.BaseDirectory, UserSettingsStore.FileName)));
            builder.Services.AddTransient<LoginForm>();
            builder.Services.AddTransient<MainForm>();
            builder.Services.AddTransient<SettingsForm>();
            builder.Services.AddTransient<CompareForm>();

            builder.Services.AddTransient<Func<SettingsForm>>(services => () => services.GetRequiredService<SettingsForm>());
            builder.Services.AddTransient<Func<SettingsForm>>(services => () => services.GetRequiredService<SettingsForm>());
            builder.Services.AddTransient<Func<CompareForm>>(services => () => services.GetRequiredService<CompareForm>());

            return builder.Build();
        }

        private static void PrepareDocumentsFolder(IServiceProvider services, Microsoft.Extensions.Logging.ILogger logger)
        {
            var folderService = services.GetRequiredService<DocumentFolderService>();

            try
            {
                if (folderService.EnsureFolderExists())
                {
                    logger.LogInformation("Documents folder created: {FolderPath}", folderService.FolderPath);
                }
            }
            catch (DocumentFolderAccessException ex)
            {
                logger.LogError(ex, "Documents folder could not be prepared: {FolderPath}", ex.FolderPath);
                ShowError($"The documents folder could not be accessed:\n{ex.FolderPath}\n\n" +
                          "You can still analyze files with Browse or drag and drop.", "Documents Folder");
            }
        }

        private static void RunSessions(IServiceProvider services, Microsoft.Extensions.Logging.ILogger logger)
        {
            while (true)
            {
                using IServiceScope session = services.CreateScope();

                var loginForm = session.ServiceProvider.GetRequiredService<LoginForm>();
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                var mainForm = session.ServiceProvider.GetRequiredService<MainForm>();
                mainForm.ShowDialog();

                if (!mainForm.LogoutRequested)
                {
                    return;
                }

                logger.LogInformation("User signed out: {Username}", loginForm.SignedInUsername);
            }
        }

        private static void HandleUiThreadException(Exception exception)
        {
            Log.Error(exception, "Unexpected error on the UI thread.");
            ShowError("An unexpected error occurred. Details were written to the log file.", "Unexpected Error");
        }

        private static void HandleFatalException(Exception? exception)
        {
            Log.Fatal(exception, "Unhandled exception. The application will close.");
            Log.CloseAndFlush();
        }

        private static void ShowError(string message, string caption) =>
            MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}