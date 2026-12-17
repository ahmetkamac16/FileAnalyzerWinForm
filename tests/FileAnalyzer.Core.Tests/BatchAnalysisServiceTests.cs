using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalyzer.Core.Tests;

public class BatchAnalysisServiceTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly BatchAnalysisService _service = new ServiceCollection()
        .AddFileAnalyzerCore()
        .BuildServiceProvider()
        .GetRequiredService<BatchAnalysisService>();

    public BatchAnalysisServiceTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    private string CreateFile(string name, string content)
    {
        string path = Path.Combine(_folder, name);
        File.WriteAllText(path, content);
        return path;
    }

    [Fact]
    public void Analyze_MultipleFiles_CombinesCountsAcrossDocuments()
    {
        string first = CreateFile("a.txt", "elma, armut.");
        string second = CreateFile("b.txt", "elma! kiraz elma");

        BatchAnalysisResult batch = _service.Analyze(new[] { first, second });

        Assert.Equal(2, batch.AnalyzedCount);
        Assert.Empty(batch.Skipped);
        Assert.Equal(5, batch.TotalWordCount);
        Assert.Equal(3, batch.DistinctWordCount);
        Assert.Equal(3, batch.TotalPunctuationCount);
        Assert.Equal(
            new[] { new WordFrequency("elma", 3), new WordFrequency("armut", 1), new WordFrequency("kiraz", 1) },
            batch.CombinedFrequencies);
    }

    [Fact]
    public void Analyze_InvalidFiles_AreSkippedAndOthersStillAnalyzed()
    {
        string valid = CreateFile("valid.txt", "elma armut");
        string empty = CreateFile("empty.txt", "   ");
        string corrupt = CreateFile("broken.docx", "this is not a real Word document");
        string missing = Path.Combine(_folder, "missing.txt");

        BatchAnalysisResult batch = _service.Analyze(new[] { valid, empty, corrupt, missing });

        Assert.Equal(1, batch.AnalyzedCount);
        Assert.Equal(3, batch.Skipped.Count);
        Assert.IsType<EmptyDocumentException>(batch.Skipped[0].Error);
        Assert.IsType<FileReadException>(batch.Skipped[1].Error);
        Assert.IsType<DocumentNotFoundException>(batch.Skipped[2].Error);
        Assert.Equal(empty, batch.Skipped[0].FilePath);
    }

    [Fact]
    public void Analyze_NoFiles_ReturnsEmptyResult()
    {
        BatchAnalysisResult batch = _service.Analyze(Array.Empty<string>());

        Assert.Equal(0, batch.AnalyzedCount);
        Assert.Equal(0, batch.TotalWordCount);
        Assert.Empty(batch.CombinedFrequencies);
    }

    [Fact]
    public void Analyze_MultipleFiles_CombinesPunctuation()
    {
        string first = CreateFile("a.txt", "elma, armut.");
        string second = CreateFile("b.txt", "elma! kiraz, elma");

        BatchAnalysisResult batch = _service.Analyze(new[] { first, second });

        Assert.Equal(
            new[] { new PunctuationCount(',', 2), new PunctuationCount('!', 1), new PunctuationCount('.', 1) },
            batch.CombinedPunctuation);
        Assert.Equal(4, batch.TotalPunctuationCount);
    }

    [Fact]
    public void Analyze_WithProgress_ReportsEachFileAndCompletion()
    {
        string first = CreateFile("a.txt", "elma");
        string second = CreateFile("b.txt", "armut");
        var progress = new RecordingProgress();

        _service.Analyze(new[] { first, second }, progress);

        Assert.Equal(new[]
        {
        new BatchProgress(0, 2, first),
        new BatchProgress(1, 2, second),
        new BatchProgress(2, 2, null)
    }, progress.Reports);
    }

    [Fact]
    public void ToCombinedResult_UsesCombinedCountsAndSourceName()
    {
        string first = CreateFile("a.txt", "elma, armut.");
        string second = CreateFile("b.txt", "elma! kiraz elma");
        BatchAnalysisResult batch = _service.Analyze(new[] { first, second });

        AnalysisResult combined = batch.ToCombinedResult("combined_2_documents");

        Assert.Equal("combined_2_documents", combined.FilePath);
        Assert.Equal(batch.TotalWordCount, combined.Words.TotalWordCount);
        Assert.Equal(batch.DistinctWordCount, combined.Words.DistinctWordCount);
        Assert.Equal(batch.CombinedFrequencies, combined.Words.Frequencies);
        Assert.Equal(batch.CombinedPunctuation, combined.Punctuation);
        Assert.Equal(new[] { new WordFrequency("elma", 3) }, combined.Words.RepeatedWords);
    }

    private sealed class RecordingProgress : IProgress<BatchProgress>
    {
        public List<BatchProgress> Reports { get; } = new();

        public void Report(BatchProgress value) => Reports.Add(value);
    }
}