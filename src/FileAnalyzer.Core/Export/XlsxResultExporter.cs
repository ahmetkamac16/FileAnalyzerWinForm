using ClosedXML.Excel;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Export
{
    public class XlsxResultExporter : ResultExporterBase
    {
        public override string FormatName => "Excel";
        public override string FileExtension => ".xlsx";

        protected override void WriteFile(AnalysisResult result, string filePath)
        {
            using var workbook = new XLWorkbook();

            AddSummarySheet(workbook, result);
            AddTableSheet(workbook, "Words", "Word",
                result.Words.Frequencies.Select(word => (word.Word, word.Count)));
            AddTableSheet(workbook, "Punctuation", "Mark",
                result.Punctuation.Select(mark => (mark.Mark.ToString(), mark.Count)));

            workbook.SaveAs(filePath);
        }

        private static void AddSummarySheet(XLWorkbook workbook, AnalysisResult result)
        {
            IXLWorksheet sheet = workbook.AddWorksheet("Summary");

            sheet.Cell(1, 1).Value = "File";
            sheet.Cell(1, 2).Value = Path.GetFileName(result.FilePath);
            sheet.Cell(2, 1).Value = "Total words";
            sheet.Cell(2, 2).Value = result.Words.TotalWordCount;
            sheet.Cell(3, 1).Value = "Distinct words";
            sheet.Cell(3, 2).Value = result.Words.DistinctWordCount;
            sheet.Cell(4, 1).Value = "Total punctuation";
            sheet.Cell(4, 2).Value = result.TotalPunctuationCount;

            sheet.Column(1).Style.Font.Bold = true;
            sheet.Columns().AdjustToContents();
        }

        private static void AddTableSheet(
            XLWorkbook workbook,
            string sheetName,
            string itemHeader,
            IEnumerable<(string Item, int Count)> rows)
        {
            IXLWorksheet sheet = workbook.AddWorksheet(sheetName);

            sheet.Cell(1, 1).Value = itemHeader;
            sheet.Cell(1, 2).Value = "Count";
            sheet.Row(1).Style.Font.Bold = true;

            int rowNumber = 2;
            foreach ((string item, int count) in rows)
            {
                sheet.Cell(rowNumber, 1).Value = item;
                sheet.Cell(rowNumber, 2).Value = count;
                rowNumber++;
            }

            sheet.SheetView.FreezeRows(1);
            sheet.Columns().AdjustToContents();
        }
    }
}