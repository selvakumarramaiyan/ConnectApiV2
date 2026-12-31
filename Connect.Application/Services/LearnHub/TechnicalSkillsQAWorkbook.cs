using Connect.Application.DTOs.Requests.LearnHub;
using ExcelDataReader;
using System.Globalization;
using System.IO.Compression;
using System.Text;

namespace Connect.Application.Services.LearnHub;

internal static class TechnicalSkillsQAWorkbook
{
    private static readonly string[] Headers =
    [
        "Description", "Type ID", "Option 1", "Option 2", "Option 3",
        "Option 4", "Ans 1", "Ans 2", "Ans 3", "Ans 4"
    ];
    private const int MaxDataRows = 10_000;
    private const long MaxExpandedBytes = 32L * 1024 * 1024;

    static TechnicalSkillsQAWorkbook() =>
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

    internal static string? Read(MemoryStream input, string extension,
        List<TechnicalSkillsQAImportRowDto> rows, CancellationToken ct)
    {
        const string invalid = "Upload a valid Excel workbook matching its .xls or .xlsx extension.";
        var bytes = input.GetBuffer().AsSpan(0, checked((int)input.Length));
        input.Position = 0;
        if (extension == ".xlsx")
        {
            if (!bytes.StartsWith(new byte[] { 0x50, 0x4B, 3, 4 })) return invalid;
            using var archive = new ZipArchive(input, ZipArchiveMode.Read, leaveOpen: true);
            if (archive.GetEntry("xl/workbook.xml") is null ||
                archive.GetEntry("[Content_Types].xml") is null) return invalid;
            if (archive.Entries.Count > 1000 || archive.Entries.Sum(e => e.Length) > MaxExpandedBytes)
                return "Workbook exceeds the permitted expanded size or entry count.";
            if (archive.Entries.Any(e => e.FullName.EndsWith("vbaProject.bin", StringComparison.OrdinalIgnoreCase)))
                return "Upload an Excel workbook without macros.";
        }
        else if (extension != ".xls" ||
            !bytes.StartsWith(new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 }))
            return invalid;

        input.Position = 0;
        using var reader = extension == ".xlsx"
            ? ExcelReaderFactory.CreateOpenXmlReader(input)
            : ExcelReaderFactory.CreateBinaryReader(input);

        string Cell(int column) => column >= reader.FieldCount ? string.Empty :
            Convert.ToString(reader.GetValue(column), CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;

        do
        {
            ct.ThrowIfCancellationRequested();
            if (!string.Equals(reader.Name, "Sheet1", StringComparison.OrdinalIgnoreCase)) continue;
            if (!reader.Read()) return "Sheet1 is empty.";
            for (var i = 0; i < Headers.Length; i++)
                if (!string.Equals(Cell(i), Headers[i], StringComparison.OrdinalIgnoreCase))
                    return $"Excel row 1, column {i + 1} must be '{Headers[i]}'.";

            var row = 1;
            while (reader.Read())
            {
                ct.ThrowIfCancellationRequested();
                row++;
                if (row > MaxDataRows + 1) return "Sheet1 exceeds 10,000 data rows.";
                var values = Enumerable.Range(0, Headers.Length).Select(Cell).ToArray();
                if (values.All(string.IsNullOrEmpty)) continue;
                if (!int.TryParse(values[1], NumberStyles.None, CultureInfo.InvariantCulture, out var type))
                    return $"Excel row {row}: Invalid question type.";

                var flags = new int[4];
                for (var i = 0; i < flags.Length; i++)
                {
                    var flag = values[i + 6];
                    if (flag is "" or "0") continue;
                    if (flag != "1") return $"Excel row {row}: Ans {i + 1} must be either 0 or 1.";
                    flags[i] = 1;
                }

                rows.Add(new TechnicalSkillsQAImportRowDto
                {
                    ExcelRowNumber = row, Question = values[0], TypeId = type,
                    Option1 = values[2], Option2 = values[3],
                    Option3 = values[4].Length == 0 ? null : values[4],
                    Option4 = values[5].Length == 0 ? null : values[5],
                    Ans1 = flags[0], Ans2 = flags[1], Ans3 = flags[2], Ans4 = flags[3]
                });
            }

            return rows.Count == 0 ? "Sheet1 contains no questions." : null;
        } while (reader.NextResult());

        return "Worksheet Sheet1 is required.";
    }
}
