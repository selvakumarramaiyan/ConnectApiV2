using System.Data.Common;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Connect.Application.Common.Helpers
{
    public static class CsvWriterHelper
    {
        private const int ExcelCellLimit = 32767;

        private static readonly Regex WhitespaceRegex =
        new(@"[\s\u200B\uFEFF]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);
        /// <summary>Reader must already be positioned on the first row.</summary>
        public static async Task WriteAsync(DbDataReader reader,TextWriter writer,CancellationToken ct,int flushEvery = 2000)
        {
            var sb = new StringBuilder();

            // Write CSV Headers
            for (var i = 0; i < reader.FieldCount; i++)
            {
                if (i > 0)
                    sb.Append(',');

                sb.Append('"')
                  .Append(reader.GetName(i).Replace("\"", "\"\""))
                  .Append('"');
            }

            sb.AppendLine();

            var rowCount = 0;

            // Read first, then process each row
            while (await reader.ReadAsync(ct))
            {
                for (var i = 0; i < reader.FieldCount; i++)
                {
                    if (i > 0)
                        sb.Append(',');

                    var value = reader.IsDBNull(i)
                        ? string.Empty
                        : Convert.ToString(
                            reader.GetValue(i),
                            CultureInfo.InvariantCulture) ?? string.Empty;

                    value = WhitespaceRegex.Replace(value, " ").Trim();

                    if (value.Length > ExcelCellLimit)
                        value = value[..ExcelCellLimit];

                    sb.Append('"')
                      .Append(value.Replace("\"", "\"\""))
                      .Append('"');
                }

                sb.AppendLine();

                if (++rowCount % flushEvery == 0)
                {
                    await writer.WriteAsync(sb.ToString());
                    await writer.FlushAsync(ct);
                    sb.Clear();
                }
            }

            // Write remaining rows
            if (sb.Length > 0)
                await writer.WriteAsync(sb.ToString());

            await writer.FlushAsync(ct);
        }
    }

}
