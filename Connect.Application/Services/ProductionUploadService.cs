using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Globalization;
using System.Net;

namespace Connect.Application.Services
{
    public class ProductionUploadService(IProductionUploadRepository repository,
        IConfiguration configuration, ILogger<ProductionUploadService> logger) : IProductionUploadService
    {
        private const long MaxFileSize = 10 * 1024 * 1024;
        private const int MaxRows = 10000;

        public async Task<ServiceResultInfo<ProductionUploadResponseDto>> UploadAsync(Stream stream, string fileName, long fileLength, 
            int clientId, string createdBy, CancellationToken cancellationToken = default)
        {
            // STEP 1 - Start
            logger.LogInformation(
                "STEP:[1] | UploadAsync | Production upload started. " +
                "FileName: {FileName}, ClientId: {ClientId}", Path.GetFileName(fileName), clientId);

            ArgumentNullException.ThrowIfNull(stream);

            // STEP 2 - Validate uploaded file
            if (fileLength <= 0 || fileLength > MaxFileSize)
            {
                logger.LogWarning("STEP:[2] | UploadAsync | Invalid file size. Size: {Size}", fileLength);
                return BadRequest("File must be between 1 byte and 10 MB.");
            }

            var extension = Path.GetExtension(fileName);

            if (!extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) &&
                !extension.Equals(".xls", StringComparison.OrdinalIgnoreCase))
            {
                logger.LogWarning("STEP:[2] | UploadAsync | Invalid file extension: {Extension}", extension);
                return BadRequest("Only .xls and .xlsx files are supported.");
            }

            if (clientId <= 0)
            {
                logger.LogWarning("STEP:[2] | UploadAsync | Invalid ClientId: {ClientId}", clientId);
                return BadRequest("Invalid ClientId.");
            }

            // Database Createdby is VARCHAR(50)
            if (string.IsNullOrWhiteSpace(createdBy) || createdBy.Length > 50)
            {
                logger.LogWarning("STEP:[2] | UploadAsync | Invalid CreatedBy.");
                return BadRequest("CreatedBy is required and must not exceed 50 characters.");
            }

            var safeFileName = Path.GetFileName(fileName);
            createdBy = createdBy.Trim();

            logger.LogInformation("STEP:[3] | UploadAsync | Upload request validation completed.");

            // STEP 4 - Copy file into memory
            await using var memory = new MemoryStream();

            await stream.CopyToAsync(memory, cancellationToken);

            if (memory.Length > MaxFileSize)
            {
                logger.LogWarning("STEP:[4] | UploadAsync | File size exceeded after reading.");
                return BadRequest("File exceeds the 10 MB limit.");
            }
            memory.Position = 0;

            logger.LogInformation("STEP:[4] | UploadAsync | File copied into memory. " +
                "Size: {FileSize}", memory.Length);

            // STEP 4A - Save uploaded Excel file physically
            string? configuredPath = configuration["ProductionUploadSavingFilesPath:filePath"];

            if (string.IsNullOrWhiteSpace(configuredPath))
            {
                throw new InvalidOperationException("Production upload saving path is not configured.");
            }

            string basePath = Path.GetFullPath(configuredPath);
            Directory.CreateDirectory(basePath);

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff", CultureInfo.InvariantCulture);
            string uniqueId = Guid.NewGuid().ToString("N")[..8];
            string physicalFileName = $"Production_{timestamp}_{uniqueId}{extension.ToLowerInvariant()}";
            string physicalPath = Path.Combine(basePath, physicalFileName);

            // Save the file
            await using (var destination = new FileStream(physicalPath, FileMode.CreateNew, FileAccess.Write, 
                FileShare.None, bufferSize: 81920, useAsync: true))
            {
                await memory.CopyToAsync(destination, cancellationToken);
                await destination.FlushAsync(cancellationToken);
            }

            logger.LogInformation("STEP:[4A] | UploadAsync | Excel file saved successfully. FileName: {FileName}", physicalFileName);

            // Reset memory position for ExcelDataReader
            memory.Position = 0;

            // STEP 5 - Read worksheet
            DataTable excelTable;

            try
            {
                excelTable = ExcelReaderHelper.ReadExcel(memory, sheetName: "Sheet1", firstRowAsHeader: false, minimumColumns: 14);
            }
            catch (Exception ex) when (ex is InvalidDataException || ex is NotSupportedException || ex is ArgumentException)
            {
                logger.LogWarning("STEP:[5] | UploadAsync | Invalid Excel workbook. " +
                    "FileName: {FileName}, Reason: {Reason}", safeFileName, ex.Message);
                return BadRequest("The uploaded file is not a valid Excel workbook or template.");
            }

            logger.LogInformation(
                "STEP:[5] | UploadAsync | Excel worksheet read successfully. " +
                "Rows: {Rows}", excelTable.Rows.Count);

            // STEP 6 - Validate worksheet
            if (excelTable.Rows.Count < 2)
            {
                logger.LogWarning("STEP:[6] | UploadAsync | Excel contains no data rows.");
                return BadRequest("Excel file contains no production records.");
            }

            if (excelTable.Rows.Count - 1 > MaxRows)
            {
                logger.LogWarning("STEP:[6] | UploadAsync | Excel row limit exceeded.");
                return BadRequest("Maximum 10,000 rows per upload.");
            }

            var headerRow = excelTable.Rows[0];

            if (NormalizeHeader(GetText(headerRow[3])) != "PROCESSDATE" || NormalizeHeader(GetText(headerRow[10])) != "PROCESSTIME")
            {
                logger.LogWarning("STEP:[6] | UploadAsync | Excel template headers are invalid.");
                return BadRequest(
                    "Invalid template. Column D must be Process_Date " +
                    "and column K must be Process_Time.");
            }

            logger.LogInformation("STEP:[6] | UploadAsync | Excel template validation completed.");

            // STEP 7 - Prepare records
            var records = new List<ProductionUploadRowDto>();
            var failedRecords = new List<string>();
            var processedMonths = new HashSet<string>();

            int totalRows = 0;

            for (int i = 1; i < excelTable.Rows.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var row = excelTable.Rows[i];
                int excelRowNumber = i + 1;

                // Ignore fully empty rows
                if (row.ItemArray.Take(14).All(IsEmpty))
                    continue;

                totalRows++;

                // Excel columns A-N
                var process = GetText(row[0]);
                var subProcess = GetText(row[1]);
                var clientName = GetText(row[4]);
                var emailSubject = GetText(row[5]);
                var status = GetText(row[7]);
                var processedBy = GetText(row[11]);
                var comments = GetText(row[12]);
                var activityId = GetText(row[13]);

                // Required values
                if (string.IsNullOrWhiteSpace(process) || string.IsNullOrWhiteSpace(subProcess) || string.IsNullOrWhiteSpace(activityId))
                {
                    failedRecords.Add($"Row {excelRowNumber}: Process, SubProcess " +
                        "or Activity ID is missing.");
                    continue;
                }

                if (activityId.Length > 50)
                {
                    failedRecords.Add($"Row {excelRowNumber}: Activity ID exceeds 50 characters.");
                    continue;
                }

                // Validate dates
                if (!TryGetDate(row[2], out var receivedDate) || !TryGetDate(row[3], out var processedDate))
                {
                    failedRecords.Add($"Row {excelRowNumber}: Invalid Received Date or Process Date.");
                    continue;
                }

                // Validate count
                if (!TryGetInteger(row[6], out var count) || count < 0)
                {
                    failedRecords.Add($"Row {excelRowNumber}: Invalid Production Count.");
                    continue;
                }

                // Validate time columns
                if (!TryGetTime(row[8], out var startTime) || !TryGetTime(row[9], out var endTime) || !TryGetTime(row[10], out var processTime))
                {
                    failedRecords.Add($"Row {excelRowNumber}: Invalid Start, End or Process Time.");
                    continue;
                }

                // Validate Processed_By
                if (!TryGetInteger(row[11], out var processedById) || processedById <= 0)
                {
                    failedRecords.Add($"Row {excelRowNumber}: Processed_By must be a numeric User ID.");
                    continue;
                }

                processedMonths.Add(processedDate.ToString("yyyy-MM", CultureInfo.InvariantCulture));
                decimal totalMinutes = (decimal)processTime.TotalMinutes;

                // Add validated row
                records.Add(new ProductionUploadRowDto
                {
                    RowNumber = excelRowNumber,
                    ReceivedDate = receivedDate,
                    ProcessedDate = processedDate,
                    Process = process,
                    SubProcess = subProcess,
                    ClientName = clientName,
                    EmailSubject = emailSubject,
                    Count = count,
                    Status = status,
                    StartTime = FormatTime(startTime),
                    EndTime = FormatTime(endTime),
                    ProcessTime = FormatTime(processTime),
                    ProcessedBy = processedById.ToString(CultureInfo.InvariantCulture),
                    ProcessComments = comments,
                    ActivityId = activityId,
                    ProcessMin = Convert.ToInt32(totalMinutes),
                    ProcessMinDecimal = Math.Round(totalMinutes, 2)
                });
            }

            logger.LogInformation(
                "STEP:[7] | UploadAsync | Excel row processing completed. " +
                "Total: {Total}, Valid: {Valid}, Invalid: {Invalid}",
                totalRows,
                records.Count,
                failedRecords.Count);

            // STEP 8 - Validate processing month
            if (processedMonths.Count > 1)
            {
                failedRecords.Add("Excel contains Process Dates from multiple months.");
            }

            logger.LogInformation(
                "STEP:[8] | UploadAsync | Processing month validation completed. " +
                "DistinctMonths: {Months}",
                processedMonths.Count);

            // Prepare upload response
            var response = new ProductionUploadResponseDto
            {
                FileName = safeFileName,
                TotalRows = totalRows,
                FailedCount = failedRecords.Count,
                FailedRecords = failedRecords
            };

            // STEP 9 - Stop on validation failures
            if (failedRecords.Count > 0)
            {
                logger.LogWarning(
                    "STEP:[9] | UploadAsync | Upload validation failed. " +
                    "ClientId: {ClientId}, FailedCount: {FailedCount}. " +
                    "No records inserted.", clientId, failedRecords.Count);

                return ServiceResultInfo<ProductionUploadResponseDto>
                    .ErrorResult("Upload validation failed. No records inserted.",
                        HttpStatusCode.BadRequest, failedRecords);
            }

            if (records.Count == 0)
            {
                logger.LogWarning("STEP:[9] | UploadAsync | No production records found.");
                return BadRequest("No production records found.");
            }

            logger.LogInformation("STEP:[9] | UploadAsync | All records validated. " +
                "ValidRecords: {Count}", records.Count);

            // STEP 10 - Execute bulk insert with ServiceExecutionHelper
            logger.LogInformation("STEP:[10] | UploadAsync | Bulk database operation started. " +
                "ClientId: {ClientId}, Records: {Count}", clientId, records.Count);

            var result = await ServiceExecutionHelper
                .ExecuteServiceCallAsync(
                    dbCall: async ct =>
                    {
                        int insertedCount = await repository.BulkInsertAsync(records, clientId, createdBy, ct);
                        response.InsertedCount = insertedCount;
                        return response;
                    },

                    resultHandler: uploadResponse =>
                    {
                        return ServiceResultInfo<ProductionUploadResponseDto>
                            .SuccessResult($"{uploadResponse.InsertedCount} records uploaded successfully.", uploadResponse);
                    },

                    logger: logger,
                    operationName: "ProductionBulkInsert",
                    logContext: new
                    {
                        ClientId = clientId,
                        RecordCount = records.Count
                    },
                    cancellationToken: cancellationToken);

            // STEP 11 - Completed
            logger.LogInformation(
                "STEP:[11] | UploadAsync | Production upload completed. " +
                "FileName: {FileName}, InsertedCount: {InsertedCount}",
                safeFileName,
                response.InsertedCount);

            return result;
        }

        private static ServiceResultInfo<ProductionUploadResponseDto> BadRequest(string message)
        {
            return ServiceResultInfo<ProductionUploadResponseDto>.ErrorResult(message, HttpStatusCode.BadRequest);
        }

        private static bool IsEmpty(object? value)
        {
            return value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(GetText(value));
        }

        private static string GetText(object? value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;

            return Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        }

        private static string NormalizeHeader(string value)
        {
            return new string(value.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
        }

        private static bool TryGetDate(object? value, out DateTime date)
        {
            date = default;

            if (value is DateTime dt)
            {
                date = dt;
            }
            else if (value is double serial)
            {
                // Excel numeric date, if supplied without date formatting
                try
                {
                    date = DateTime.FromOADate(serial);
                }
                catch (ArgumentException)
                {
                    return false;
                }
            }
            else
            {
                string[] formats =
                {
                    "dd/MM/yyyy",
                    "d/M/yyyy",
                    "dd-MM-yyyy",
                    "d-M-yyyy",
                    "yyyy-MM-dd",
                    "yyyy-MM-dd HH:mm:ss"
                };

                if (!DateTime.TryParseExact(GetText(value), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return false;
                }
            }

            return date >= new DateTime(1753, 1, 1) && date <= new DateTime(9999, 12, 31);
        }

        private static bool TryGetInteger(object? value, out int result)
        {
            result = 0;

            if (value == null || value == DBNull.Value)
                return false;

            if (value is int integer)
            {
                result = integer;
                return true;
            }

            if (value is double number)
            {
                if (!double.IsFinite(number) || number < int.MinValue || number > int.MaxValue || Math.Truncate(number) != number)
                {
                    return false;
                }

                result = (int)number;
                return true;
            }

            return int.TryParse(GetText(value), NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
        }

        private static bool TryGetTime(object? value, out TimeSpan time)
        {
            time = default;

            if (value is TimeSpan span)
            {
                time = span;
                return IsValidTime(time);
            }

            if (value is DateTime dateTime)
            {
                time = dateTime.TimeOfDay;
                return true;
            }

            if (value is double numeric && double.IsFinite(numeric) && numeric >= 0 && numeric < 1)
            {
                time = TimeSpan.FromDays(numeric);
                return IsValidTime(time);
            }

            var text = GetText(value);

            if (TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out time))
            {
                return IsValidTime(time);
            }

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
            {
                time = dateTime.TimeOfDay;
                return true;
            }

            return false;
        }

        private static bool IsValidTime(TimeSpan time)
        {
            return time >= TimeSpan.Zero && time < TimeSpan.FromDays(1);
        }

        private static string FormatTime(TimeSpan time)
        {
            return time.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
        }
    }
}
