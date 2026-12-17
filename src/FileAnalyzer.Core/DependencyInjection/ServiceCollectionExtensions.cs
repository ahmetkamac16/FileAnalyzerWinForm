using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Readers;
using Microsoft.Extensions.DependencyInjection;
using FileAnalyzer.Core.TextComparison;

namespace FileAnalyzer.Core.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFileAnalyzerCore(this IServiceCollection services)
        {
            AddImplementationsOf<IFileReader>(services);
            AddImplementationsOf<IResultExporter>(services);

            services.AddSingleton<FileReaderFactory>();
            services.AddSingleton<DocumentTextReader>();
            services.AddSingleton(_ => new TextAnalyzer(StopWords.Default));
            services.AddSingleton<PunctuationAnalyzer>();
            services.AddSingleton<DocumentAnalysisService>();
            services.AddSingleton<BatchAnalysisService>();
            services.AddSingleton<TextDiffer>();
            services.AddSingleton<TextComparisonService>();
            services.AddTransient(_ => new DocumentFolderWatcher(TimeSpan.FromMilliseconds(500)));

            return services;
        }

        private static void AddImplementationsOf<TInterface>(IServiceCollection services)
        {
            var implementationTypes = typeof(TInterface).Assembly
                .GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(TInterface).IsAssignableFrom(type));

            foreach (Type implementationType in implementationTypes)
            {
                services.AddSingleton(typeof(TInterface), implementationType);
            }
        }
    }
}