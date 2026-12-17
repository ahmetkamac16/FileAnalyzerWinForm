using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using FileAnalyzer.Core.DependencyInjection;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.TextComparison;
using Microsoft.Extensions.DependencyInjection;
using W = DocumentFormat.OpenXml.Wordprocessing;
using PdfDocumentBuilder = UglyToad.PdfPig.Writer.PdfDocumentBuilder;
using PdfPageSize = UglyToad.PdfPig.Content.PageSize;
using PdfPoint = UglyToad.PdfPig.Core.PdfPoint;
using Standard14Font = UglyToad.PdfPig.Fonts.Standard14Fonts.Standard14Font;

namespace FileAnalyzer.Core.Tests;

public class TextComparisonScenarioTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly TextComparisonService _service = new ServiceCollection()
        .AddFileAnalyzerCore()
        .BuildServiceProvider()
        .GetRequiredService<TextComparisonService>();

    public TextComparisonScenarioTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    // File helpers

    private string CreateTxt(string name, string content)
    {
        string path = Path.Combine(_folder, name);
        File.WriteAllText(path, content);
        return path;
    }

    private string CreatePdf(string name, string text)
    {
        string path = Path.Combine(_folder, name);
        var builder = new PdfDocumentBuilder();
        var page = builder.AddPage(PdfPageSize.A4);
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);
        page.AddText(text, 12, new PdfPoint(25, 700), font);
        File.WriteAllBytes(path, builder.Build());
        return path;
    }

    private string CreateDocx(string name, params string[] paragraphs)
    {
        string path = Path.Combine(_folder, name);
        using (var document = WordprocessingDocument.Create(path, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
        {
            MainDocumentPart mainPart = document.AddMainDocumentPart();
            mainPart.Document = new W.Document(new W.Body(
                paragraphs.Select(text => new W.Paragraph(new W.Run(new W.Text(text))))));
        }

        return path;
    }

    private string CreateXlsx(string name, params string[] cells)
    {
        string path = Path.Combine(_folder, name);
        using (var workbook = new XLWorkbook())
        {
            IXLWorksheet sheet = workbook.AddWorksheet("Sheet1");
            for (int row = 0; row < cells.Length; row++)
            {
                sheet.Cell(row + 1, 1).Value = cells[row];
            }

            workbook.SaveAs(path);
        }

        return path;
    }

    private TextComparisonResult CompareFiles(string leftPath, string rightPath) =>
        _service.Compare(
            _service.Load(ComparisonSide.Left, leftPath),
            _service.Load(ComparisonSide.Right, rightPath));

    // File types

    [Fact]
    public void Compare_PdfFiles_DetectsChangedLine()
    {
        TextComparisonResult result = CompareFiles(
            CreatePdf("a.pdf", "Hello PDF world"),
            CreatePdf("b.pdf", "Hello PDF there"));

        Assert.True(result.HasDifferences);
        Assert.Equal(1, result.ModifiedLineCount);
    }

    [Fact]
    public void Compare_IdenticalPdfFiles_HaveNoDifferences()
    {
        TextComparisonResult result = CompareFiles(
            CreatePdf("a.pdf", "Hello PDF world"),
            CreatePdf("b.pdf", "Hello PDF world"));

        Assert.False(result.HasDifferences);
        Assert.Equal(1.0, result.Similarity);
    }

    [Fact]
    public void Compare_DocxFiles_ComparesParagraphsAsLines()
    {
        TextComparisonResult result = CompareFiles(
            CreateDocx("a.docx", "Birinci paragraf", "İkinci paragraf"),
            CreateDocx("b.docx", "Birinci paragraf", "Üçüncü paragraf"));

        Assert.Equal([DiffLineType.Unchanged, DiffLineType.Modified], result.LeftLines.Select(line => line.Type));
        Assert.Equal("Üçüncü paragraf", result.RightLines[1].Text);
    }

    [Fact]
    public void Compare_XlsxFiles_DetectsAddedCell()
    {
        TextComparisonResult result = CompareFiles(
            CreateXlsx("a.xlsx", "Elma", "Armut"),
            CreateXlsx("b.xlsx", "Elma", "Armut", "Kiraz"));

        Assert.Equal(1, result.InsertedLineCount);
        Assert.Equal(0, result.DeletedLineCount);
        Assert.Equal(0, result.ModifiedLineCount);
        Assert.Equal("Kiraz", result.RightLines[2].Text);
    }

    // Content

    [Fact]
    public void Compare_OneSideEmpty_EverythingOnOtherSideIsChanged()
    {
        TextComparisonResult result = CompareFiles(
            CreateTxt("empty.txt", string.Empty),
            CreateTxt("full.txt", "bir\niki"));

        Assert.True(result.HasDifferences);
        Assert.Equal(0, result.Similarity);
        Assert.DoesNotContain(result.RightLines, line => line.Type == DiffLineType.Unchanged);
    }

    [Fact]
    public void Compare_TurkishAndSpecialCharacters_ArePreservedInSegments()
    {
        const string leftText = "çiçek {ağaç} \\ dal";
        const string rightText = "çiçek {ağaç} \\ yol";

        TextComparisonResult result = CompareFiles(
            CreateTxt("a.txt", leftText),
            CreateTxt("b.txt", rightText));

        DiffLine left = result.LeftLines[0];
        DiffLine right = result.RightLines[0];

        Assert.Equal(leftText, left.Text);
        Assert.Equal(rightText, right.Text);
        Assert.Equal(left.Text, string.Concat(left.Segments.Select(segment => segment.Text)));
        Assert.Equal(right.Text, string.Concat(right.Segments.Select(segment => segment.Text)));
        Assert.Equal(1, result.ModifiedLineCount);
    }

    [Fact]
    public void Compare_SwappedSides_SwapsAddedAndRemovedLines()
    {
        LoadedDocument shorter = _service.Load(ComparisonSide.Left, CreateTxt("a.txt", "a\nc"));
        LoadedDocument longer = _service.Load(ComparisonSide.Right, CreateTxt("b.txt", "a\nb\nc"));

        TextComparisonResult original = _service.Compare(shorter, longer);
        TextComparisonResult swapped = _service.Compare(longer, shorter);

        Assert.Equal(1, original.InsertedLineCount);
        Assert.Equal(0, original.DeletedLineCount);
        Assert.Equal(0, swapped.InsertedLineCount);
        Assert.Equal(1, swapped.DeletedLineCount);
        Assert.Equal(original.Similarity, swapped.Similarity, precision: 10);
    }

    // Errors

    [Fact]
    public void Load_CorruptDocx_ThrowsWithReadErrorCause()
    {
        string path = CreateTxt("broken.docx", "this is not a real Word document");

        var ex = Assert.Throws<TextComparisonException>(() => _service.Load(ComparisonSide.Right, path));

        Assert.Equal(ComparisonSide.Right, ex.Side);
        Assert.IsType<FileReadException>(ex.InnerException);
    }

    [Fact]
    public void Compare_FilesDeletedAfterLoading_UsesLoadedText()
    {
        string leftPath = CreateTxt("a.txt", "ali\nahmet");
        string rightPath = CreateTxt("b.txt", "ali\nmehmet");
        LoadedDocument left = _service.Load(ComparisonSide.Left, leftPath);
        LoadedDocument right = _service.Load(ComparisonSide.Right, rightPath);

        File.Delete(leftPath);
        File.Delete(rightPath);
        TextComparisonResult result = _service.Compare(left, right);

        Assert.Equal(1, result.ModifiedLineCount);
    }
}