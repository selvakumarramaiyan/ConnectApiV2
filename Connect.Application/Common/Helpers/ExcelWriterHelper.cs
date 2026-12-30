using ClosedXML.Excel;
using System.Data;

namespace Connect.Application.Common.Helpers
{
    public static class ExcelWriterHelper
    {
        public static byte[] WriteExcel(DataTable dataTable,string sheetName = "Sheet1", bool includeHeaders = true, bool autoFitColumns = true)
        {
            ArgumentNullException.ThrowIfNull(dataTable);

            if (dataTable.Columns.Count == 0)
                throw new InvalidDataException("No columns found to export.");

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add(
                string.IsNullOrWhiteSpace(sheetName) ? "Sheet1" : sheetName);

            // Write column headers
            if (includeHeaders)
            {
                for (int col = 0; col < dataTable.Columns.Count; col++)
                {
                    worksheet.Cell(1, col + 1).Value =
                        dataTable.Columns[col].ColumnName;
                }

                var headerRange = worksheet.Range(
                    1, 1, 1, dataTable.Columns.Count);

                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;
            }

            // Write data rows
            // Write data rows
            int startRow = includeHeaders ? 2 : 1;

            for (int row = 0; row < dataTable.Rows.Count; row++)
            {
                for (int col = 0; col < dataTable.Columns.Count; col++)
                {
                    var value = dataTable.Rows[row][col];
                    var cell = worksheet.Cell(startRow + row, col + 1);

                    if (value == DBNull.Value)
                    {
                        cell.Clear();
                    }
                    else
                    {
                        cell.Value = XLCellValue.FromObject(value);
                    }
                }
            }

            // Auto-fit columns
            if (autoFitColumns)
                worksheet.Columns().AdjustToContents();

            // Freeze header row
            if (includeHeaders)
                worksheet.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();
        }
    }
}

