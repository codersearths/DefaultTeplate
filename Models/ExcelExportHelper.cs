using ClosedXML.Excel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.ComponentModel;
using System.Data;

namespace WebApplication1.Models
{
    public static class ExcelExportHelper
    {
        public static byte[] ExportToExcel(DataTable data, string sheetName = "Sheet1")
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(sheetName);
                worksheet.Cell(1, 1).InsertTable(data);
                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;
                for (int c = 1; c <= data.Columns.Count; c++)
                {
                    worksheet.Column(c).Style.NumberFormat.Format = "@";
                    worksheet.Column(c).AdjustToContents();
                }
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}
