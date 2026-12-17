using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.TextComparison;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalyzer.Core.Tests;

public class TextComparisonServiceTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly TextComparisonService _service = new ServiceCollection()
        .AddFileAnalyzerCore()
        .BuildServiceProvider()
        .GetRequiredService<TextComparisonService>();

    public TextComparisonServiceTests()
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
    public void Load_TxtFile_ReturnsPathAndNormalizedText()
    {
        string path = CreateFile("a.txt", "bir\r\niki");

        LoadedDocument document = _service.Load(ComparisonSide.Left, path);

        Assert.Equal(path, document.FilePath);
        Assert.Equal("bir\niki", document.Text);
        Assert.Equal(".txt", document.Extension);
    }

    [Fact]
    public void Load_EmptyFile_ReturnsEmptyText()
    {
        string path = CreateFile("empty.txt", string.Empty);

        LoadedDocument document = _service.Load(ComparisonSide.Left, path);

        Assert.Equal(string.Empty, document.Text);
    }

    [Fact]
    public void Load_MissingFile_ThrowsWithSideAndCause()
    {
        string path = Path.Combine(_folder, "missing.txt");

        var ex = Assert.Throws<TextComparisonException>(() => _service.Load(ComparisonSide.Right, path));

        Assert.Equal(ComparisonSide.Right, ex.Side);
        Assert.Equal(path, ex.FilePath);
        Assert.IsType<DocumentNotFoundException>(ex.InnerException);
    }

    [Fact]
    public void Load_UnsupportedFile_ThrowsWithSideAndCause()
    {
        string path = CreateFile("image.jpg", "not text");

        var ex = Assert.Throws<TextComparisonException>(() => _service.Load(ComparisonSide.Left, path));

        Assert.Equal(ComparisonSide.Left, ex.Side);
        Assert.IsType<UnsupportedFileTypeException>(ex.InnerException);
    }

    [Fact]
    public void Compare_SameFileType_ReturnsDifferences()
    {
        LoadedDocument left = _service.Load(ComparisonSide.Left, CreateFile("a.txt", "ali\nahmet"));
        LoadedDocument right = _service.Load(ComparisonSide.Right, CreateFile("b.txt", "ali\nmehmet"));

        TextComparisonResult result = _service.Compare(left, right);

        Assert.True(result.HasDifferences);
        Assert.Equal(1, result.ModifiedLineCount);
    }

    [Fact]
    public void Compare_DifferentFileTypes_ThrowsFileTypeMismatchException()
    {
        var left = new LoadedDocument(@"C:\Docs\a.docx", "metin");
        var right = new LoadedDocument(@"C:\Docs\b.xlsx", "metin");

        var ex = Assert.Throws<FileTypeMismatchException>(() => _service.Compare(left, right));

        Assert.Equal(".docx", ex.LeftExtension);
        Assert.Equal(".xlsx", ex.RightExtension);
    }

    [Fact]
    public void Compare_ExtensionsDifferOnlyInCase_AreCompared()
    {
        var left = new LoadedDocument(@"C:\Docs\a.TXT", "metin");
        var right = new LoadedDocument(@"C:\Docs\b.txt", "metin");

        TextComparisonResult result = _service.Compare(left, right);

        Assert.False(result.HasDifferences);
    }

    [Theory]
    [InlineData("a.txt", "b.txt", true)]
    [InlineData("a.PDF", "b.pdf", true)]
    [InlineData("a.docx", "b.xlsx", false)]
    [InlineData("a.txt", "b", false)]
    public void AreSameFileType_ComparesExtensionsIgnoringCase(string left, string right, bool expected)
    {
        Assert.Equal(expected, TextComparisonService.AreSameFileType(left, right));
    }
}