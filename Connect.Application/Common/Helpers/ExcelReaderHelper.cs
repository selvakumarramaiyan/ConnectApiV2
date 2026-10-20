using ExcelDataReader;
using System.Data;
using System.Text;

namespace Connect.Application.Common.Helpers
{
    public static class ExcelReaderHelper
    {
        static ExcelReaderHelper()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public static DataTable ReadExcel(Stream stream, string? sheetName = null, bool firstRowAsHeader = false, int minimumColumns = 0)
        {
            ArgumentNullException.ThrowIfNull(stream);

            if (!stream.CanRead)
                throw new InvalidDataException("Excel stream is not readable.");

            if (stream.CanSeek)
                stream.Position = 0;

            using var reader = ExcelReaderFactory.CreateReader(stream);

            var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataTableConfiguration
                {
                    UseHeaderRow = firstRowAsHeader
                }
            });

            if (dataSet.Tables.Count == 0)
            {
                throw new InvalidDataException("No worksheets found in the Excel file.");
            }

            DataTable? table;

            // Select worksheet dynamically
            if (string.IsNullOrWhiteSpace(sheetName))
            {
                // Default: first worksheet
                table = dataSet.Tables[0];
            }
            else
            {
                // Select worksheet by name
                table = dataSet.Tables.Cast<DataTable>()
                    .FirstOrDefault(x => string.Equals(x.TableName, sheetName, StringComparison.OrdinalIgnoreCase));
            }

            if (table == null)
            {
                throw new InvalidDataException($"Worksheet '{sheetName}' was not found.");
            }

            if (table.Columns.Count < minimumColumns)
            {
                throw new InvalidDataException($"Invalid Excel template. " +
                    $"Expected at least {minimumColumns} columns.");
            }

            return table;
        }
    }
}
