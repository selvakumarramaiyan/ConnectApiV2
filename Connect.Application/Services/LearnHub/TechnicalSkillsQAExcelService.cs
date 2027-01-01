using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Xml;
using UploadResult = Connect.Application.Common.Models.ServiceResultInfo<Connect.Application.DTOs.Responses.LearnHub.TechnicalSkillsQAUploadResponseDto>;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsQAExcelService(
    ITechnicalSkillsQAService qaService,
    ILogger<TechnicalSkillsQAExcelService> logger) : ITechnicalSkillsQAExcelService
{
    public const string TemplateName = "TechnicalSkillsQA.xlsx";
    private const int MaxFileBytes = 5 * 1024 * 1024;

    public async Task<byte[]> DownloadTemplateAsync(int actorUserId, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "STEP:[2] | DownloadTemplateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
            actorUserId, Activity.Current?.TraceId.ToString());

        var path = Path.Combine(AppContext.BaseDirectory, "Templates", TemplateName);
        return await File.ReadAllBytesAsync(path, cancellationToken);
    }

    public async Task<UploadResult> UploadAsync(int courseVId, TechnicalSkillsQAUploadRequestDto request,
        int actorUserId, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();
        logger.LogInformation(
            "STEP:[2] | UploadAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId}",
            actorUserId, traceId, courseVId);

        if (courseVId <= 0)
            return UploadResult.ErrorResult("Course ID must be a positive integer.");

        // The form DTO handles required, empty-file and extension validation.
        var file = request.File;
        if (file is null)
            return UploadResult.ErrorResult("Please select an Excel file.");
        if (file.Length > MaxFileBytes)
            return UploadResult.ErrorResult("The Excel file exceeds 5 MB.");

        cancellationToken.ThrowIfCancellationRequested();
        using var input = new MemoryStream((int)file.Length);
        await file.CopyToAsync(input, cancellationToken);

        var rows = new List<TechnicalSkillsQAImportRowDto>();
        try
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var error = TechnicalSkillsQAWorkbook.Read(input, extension, rows, cancellationToken);
            if (error is not null)
                return UploadResult.ErrorResult(error);
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or XmlException
            or FormatException or ArgumentException or NotSupportedException or OverflowException
            or IndexOutOfRangeException or InvalidOperationException
            || ex.GetType().Namespace == "ExcelDataReader.Exceptions")
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogWarning(
                "STEP:[2] | UploadAsync | Invalid workbook | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | ErrorType: {ErrorType}",
                actorUserId, traceId, courseVId, ex.GetType().Name);
            return UploadResult.ErrorResult("Cannot read the workbook. Upload a valid, unprotected .xls or .xlsx file.");
        }

        // Keep database exceptions outside the workbook error handler.
        return await qaService.ImportAsync(courseVId, rows, request.ReplaceExisting,
            actorUserId, cancellationToken);
    }
}
