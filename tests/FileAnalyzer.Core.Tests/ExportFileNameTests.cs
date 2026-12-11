using System.Text.RegularExpressions;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class ExportFileNameTests
{
    [Fact]
    public void Create_UsesSourceFileNameAndTimestampWithoutExtension()
    {
        var result = new AnalysisResult(
            Path.Combine("docs", "rapor.pdf"),
            new WordAnalysisResult(0, 0, Array.Empty<WordFrequency>()),
            Array.Empty<PunctuationCount>());

        string fileName = ExportFileName.Create(result);

        Assert.Matches(new Regex(@"^rapor_\d{8}_\d{6}$"), fileName);
    }
}