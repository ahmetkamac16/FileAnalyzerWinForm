using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Readers;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalyzer.Core.Tests;

public class DocumentTextReaderTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly DocumentTextReader _reader = new ServiceCollection()
        .AddFileAnalyzerCore()
        .BuildServiceProvider()
        .GetRequiredService<DocumentTextReader>();

    public DocumentTextReaderTests()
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
    public void ReadText_TxtFile_ReturnsContent()
    {
        string path = CreateFile("a.txt", "elma armut");

        Assert.Equal("elma armut", _reader.ReadText(path));
    }

    [Fact]
    public void ReadText_MixedLineEndings_NormalizesToLineFeed()
    {
        string path = CreateFile("a.txt", "bir\r\niki\rüç\ndört");

        Assert.Equal("bir\niki\nüç\ndört", _reader.ReadText(path));
    }

    [Fact]
    public void ReadText_DecomposedCharacters_NormalizesToComposedForm()
    {
        string path = CreateFile("a.txt", "s\u0327eker");

        Assert.Equal("\u015Feker", _reader.ReadText(path));
    }

    [Fact]
    public void ReadText_EmptyFile_ReturnsEmptyText()
    {
        string path = CreateFile("empty.txt", string.Empty);

        Assert.Equal(string.Empty, _reader.ReadText(path));
    }

    [Fact]
    public void ReadText_MissingFile_ThrowsDocumentNotFoundException()
    {
        string path = Path.Combine(_folder, "missing.txt");

        Assert.Throws<DocumentNotFoundException>(() => _reader.ReadText(path));
    }

    [Fact]
    public void ReadText_UnsupportedExtension_ThrowsUnsupportedFileTypeException()
    {
        string path = CreateFile("image.jpg", "not text");

        Assert.Throws<UnsupportedFileTypeException>(() => _reader.ReadText(path));
    }

    [Fact]
    public void ReadText_CorruptDocx_ThrowsFileReadException()
    {
        string path = CreateFile("broken.docx", "this is not a real Word document");

        Assert.Throws<FileReadException>(() => _reader.ReadText(path));
    }
}