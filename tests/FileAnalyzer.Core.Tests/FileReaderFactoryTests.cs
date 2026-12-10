using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Readers;

namespace FileAnalyzer.Core.Tests;

public class FileReaderFactoryTests
{
    private readonly FileReaderFactory _factory = new(new IFileReader[]
    {
        new TxtFileReader(),
        new DocxFileReader(),
        new PdfFileReader(),
        new XlsxFileReader()
    });

    [Theory]
    [InlineData("report.txt", typeof(TxtFileReader))]
    [InlineData("REPORT.TXT", typeof(TxtFileReader))]
    [InlineData("letter.docx", typeof(DocxFileReader))]
    [InlineData("invoice.PDF", typeof(PdfFileReader))]
    [InlineData("budget.xlsx", typeof(XlsxFileReader))]

    public void GetReader_SupportedExtension_ReturnsMatchingReader(string filePath, Type expectedReaderType)
    {
        IFileReader reader = _factory.GetReader(filePath);

        Assert.IsType(expectedReaderType, reader);
    }

    [Theory]
    [InlineData("data.csv", ".csv")]
    [InlineData("README", "")]
    public void GetReader_UnsupportedExtension_ThrowsWithExtension(string filePath, string expectedExtension)
    {
        var exception = Assert.Throws<UnsupportedFileTypeException>(() => _factory.GetReader(filePath));

        Assert.Equal(expectedExtension, exception.Extension);
    }

    [Fact]
    public void SupportedExtensions_AreSortedAlphabetically()
    {
        var factory = new FileReaderFactory(new IFileReader[]
        {
            new PdfFileReader(), new TxtFileReader(), new DocxFileReader()
        });

        Assert.Equal(new[] { ".docx", ".pdf", ".txt" }, factory.SupportedExtensions);
    }

    [Theory]
    [InlineData("report.txt", true)]
    [InlineData("REPORT.PDF", true)]
    [InlineData(@"C:\Docs\budget.xlsx", true)]
    [InlineData("photo.png", false)]
    [InlineData("archive.docx.zip", false)]
    [InlineData("README", false)]
    public void IsSupported_ReturnsWhetherAReaderExists(string filePath, bool expected)
    {
        Assert.Equal(expected, _factory.IsSupported(filePath));
    }
}