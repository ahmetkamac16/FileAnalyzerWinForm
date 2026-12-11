using ClosedXML.Excel;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class XlsxResultExporterTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly XlsxResultExporter _exporter = new();

    public XlsxResultExporterTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    private static AnalysisResult CreateResult()
    {
        var words = new[] { new WordFrequency("elma", 3), new WordFrequency("çiçek", 1) };
        return new AnalysisResult(
            Path.Combine("docs", "ornek.txt"),
            new WordAnalysisResult(4, 2, words),
            new[] { new PunctuationCount('.', 5), new PunctuationCount('=', 1) });
    }

    private string ExportToTempFile()
    {
        string filePath = Path.Combine(_folder, "result.xlsx");
        _exporter.ExportToFile(CreateResult(), filePath);
        return filePath;
    }

    [Fact]
    public void ExportToFile_CreatesSummaryWordsAndPunctuationSheets()
    {
        using var workbook = new XLWorkbook(ExportToTempFile());

        Assert.Equal(new[] { "Summary", "Words", "Punctuation" }, workbook.Worksheets.Select(sheet => sheet.Name));
    }

    [Fact]
    public void ExportToFile_SummarySheetContainsCountsAsNumbers()
    {
        using var workbook = new XLWorkbook(ExportToTempFile());
        IXLWorksheet summary = workbook.Worksheet("Summary");

        Assert.Equal("ornek.txt", summary.Cell(1, 2).GetString());
        Assert.Equal(4, summary.Cell(2, 2).GetValue<int>());
        Assert.Equal(2, summary.Cell(3, 2).GetValue<int>());
        Assert.Equal(6, summary.Cell(4, 2).GetValue<int>());
    }

    [Fact]
    public void ExportToFile_WordsAndPunctuationKeepOrderAndStoreMarksAsText()
    {
        using var workbook = new XLWorkbook(ExportToTempFile());
        IXLWorksheet wordsSheet = workbook.Worksheet("Words");
        IXLWorksheet punctuationSheet = workbook.Worksheet("Punctuation");

        Assert.Equal("Word", wordsSheet.Cell(1, 1).GetString());
        Assert.Equal("elma", wordsSheet.Cell(2, 1).GetString());
        Assert.Equal(3, wordsSheet.Cell(2, 2).GetValue<int>());
        Assert.Equal("çiçek", wordsSheet.Cell(3, 1).GetString());

        Assert.Equal(".", punctuationSheet.Cell(2, 1).GetString());
        Assert.Equal(XLDataType.Text, punctuationSheet.Cell(3, 1).DataType);
        Assert.Equal("=", punctuationSheet.Cell(3, 1).GetString());
    }
}