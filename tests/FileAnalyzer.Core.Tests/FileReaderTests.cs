using FileAnalyzer.Core.Readers;
using W = DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using PdfDocumentBuilder = UglyToad.PdfPig.Writer.PdfDocumentBuilder;
using PdfPageSize = UglyToad.PdfPig.Content.PageSize;
using PdfPoint = UglyToad.PdfPig.Core.PdfPoint;
using Standard14Font = UglyToad.PdfPig.Fonts.Standard14Fonts.Standard14Font;
using ClosedXML.Excel;

namespace FileAnalyzer.Core.Tests;

public class FileReaderTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    public FileReaderTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public void TxtFileReader_ReadsTurkishCharacters()
    {
        string path = Path.Combine(_folder, "turkish.txt");
        const string content = "Çalışkan öğrenci, Iğdır'dan İzmir'e geldi.";
        File.WriteAllText(path, content);

        string text = new TxtFileReader().ReadText(path);

        Assert.Equal(content, text);
    }

    [Fact]
    public void DocxFileReader_ReadsParagraphsOnSeparateLines()
    {
        string path = Path.Combine(_folder, "letter.docx");
        using (var document = WordprocessingDocument.Create(path, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
        {
            MainDocumentPart mainPart = document.AddMainDocumentPart();
            mainPart.Document = new W.Document(new W.Body(
                new W.Paragraph(new W.Run(new W.Text("Birinci paragraf"))),
                new W.Paragraph(new W.Run(new W.Text("İkinci paragraf")))));
        }

        string text = new DocxFileReader().ReadText(path);

        Assert.Equal($"Birinci paragraf{Environment.NewLine}İkinci paragraf", text);
    }

    [Fact]
    public void DocxFileReader_DocumentWithoutBody_ReturnsEmptyText()
    {
        string path = Path.Combine(_folder, "no-body.docx");
        using (var document = WordprocessingDocument.Create(path, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
        {
            MainDocumentPart mainPart = document.AddMainDocumentPart();
            mainPart.Document = new W.Document();
        }

        string text = new DocxFileReader().ReadText(path);

        Assert.Equal(string.Empty, text);
    }

    [Fact]
    public void PdfFileReader_ReadsWordsFromPage()
    {
        string path = Path.Combine(_folder, "sample.pdf");
        var builder = new PdfDocumentBuilder();
        var page = builder.AddPage(PdfPageSize.A4);
        var font = builder.AddStandard14Font(Standard14Font.Helvetica);
        page.AddText("Hello PDF world", 12, new PdfPoint(25, 700), font);
        File.WriteAllBytes(path, builder.Build());

        string text = new PdfFileReader().ReadText(path);

        Assert.Equal("Hello PDF world", text);
    }

    [Fact]
    public void XlsxFileReader_ReadsTextCellsFromAllSheets()
    {
        string path = Path.Combine(_folder, "table.xlsx");
        using (var workbook = new XLWorkbook())
        {
            IXLWorksheet first = workbook.AddWorksheet("First");
            first.Cell("A1").Value = "Elma";
            first.Cell("B1").Value = "Armut";

            IXLWorksheet second = workbook.AddWorksheet("Second");
            second.Cell("A1").Value = "Kiraz";

            workbook.SaveAs(path);
        }

        string text = new XlsxFileReader().ReadText(path);

        Assert.Equal($"Elma{Environment.NewLine}Armut{Environment.NewLine}Kiraz", text);
    }

    [Fact]
    public void XlsxFileReader_IgnoresNumericAndBlankCells()
    {
        string path = Path.Combine(_folder, "mixed.xlsx");
        using (var workbook = new XLWorkbook())
        {
            IXLWorksheet sheet = workbook.AddWorksheet("Sheet1");
            sheet.Cell("A1").Value = "Toplam";
            sheet.Cell("B1").Value = 42;
            sheet.Cell("C1").Value = "   ";

            workbook.SaveAs(path);
        }

        string text = new XlsxFileReader().ReadText(path);

        Assert.Equal("Toplam", text);
    }

    [Fact]
    public void XlsxFileReader_EmptyWorkbook_ReturnsEmptyText()
    {
        string path = Path.Combine(_folder, "empty.xlsx");
        using (var workbook = new XLWorkbook())
        {
            workbook.AddWorksheet("Sheet1");
            workbook.SaveAs(path);
        }

        string text = new XlsxFileReader().ReadText(path);

        Assert.Equal(string.Empty, text);
    }
}