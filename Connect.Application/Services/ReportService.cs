using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Data.Common;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Connect.Application.ReportService;

public sealed class ReportService(IReportRepository repository, ILogger<ReportService> logger) : IReportService
{  
    public Task<ServiceResultInfo<ConsolidatedReportStreamDto?>> GetConsolidatedReportAsync(ConsolidatedReportRequestDto request, int actorUserId, string actorRoleId, CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<ConsolidatedReportStreamDto?>(
                async ct =>
                {
                    var reader = await repository.OpenConsolidatedReportAsync(request, actorUserId, actorRoleId, ct);
                    if (reader is null)
                        return null;

                    var fileName = $"Consolidated_Report_{request.FromDate!.Value:yyyyMMdd}_to_{request.ToDate!.Value:yyyyMMdd}.csv";
                    return new ConsolidatedReportStreamDto(reader, fileName);
                },
                data => data is null
                    ? ServiceResultInfo<ConsolidatedReportStreamDto?>.ErrorResult("No data found.", HttpStatusCode.NotFound)
                    : ServiceResultInfo<ConsolidatedReportStreamDto?>.SuccessResult("Report ready.", data),
                logger,
                nameof(GetConsolidatedReportAsync),
                new { request.FromDate, request.ToDate },
                cancellationToken);
        }
    public Task<ServiceResultInfo<ConsolidatedReportStreamDto?>>GetSpliConsolidatedReportAsync(ConsolidatedSpliReportRequestDto request,CancellationToken cancellationToken)
    {
        return ServiceExecutionHelper.ExecuteServiceCallAsync<ConsolidatedReportStreamDto?>(
            async ct =>
            {
                var reader = await repository.OpenSpliConsolidatedReportAsync(
                    request,
                    ct);

                if (reader is null)
                    return null;

                var fileName =
                    $"SPLI_Consolidated_Report_{request.FromDate!.Value:yyyyMMdd}_to_{request.ToDate!.Value:yyyyMMdd}.csv";

                return new ConsolidatedReportStreamDto(reader, fileName);
            },
            data => data is null
                ? ServiceResultInfo<ConsolidatedReportStreamDto?>.ErrorResult(
                    "No data found.",
                    HttpStatusCode.NotFound)
                : ServiceResultInfo<ConsolidatedReportStreamDto?>.SuccessResult(
                    "SPLI Consolidated Report ready.",
                    data),
            logger,
            nameof(GetSpliConsolidatedReportAsync),
            new { request.FromDate, request.ToDate },
            cancellationToken);
    }

}

// Holds the open reader (already on the first row) and the download file name
public sealed class ConsolidatedReportStreamDto(DbDataReader reader, string fileName) : IAsyncDisposable
{
    public DbDataReader Reader => reader;
    public string FileName => fileName;

    public ValueTask DisposeAsync() => reader.DisposeAsync();   // closes the connection too
}

// Streams the rows to the response as a CSV download, then disposes the reader
public sealed class CsvStreamResult(ConsolidatedReportStreamDto source) : IActionResult
{
    public async Task ExecuteResultAsync(ActionContext context)
    {
        var response = context.HttpContext.Response;
        var ct = context.HttpContext.RequestAborted;

        response.ContentType = "text/csv; charset=utf-8";
        response.Headers.ContentDisposition =
            new ContentDispositionHeaderValue("attachment") { FileName = source.FileName }.ToString();

        await using (source)
        {
            await using var writer = new StreamWriter(response.Body, new UTF8Encoding(true), 64 * 1024, leaveOpen: true);
            await CsvWriterHelper.WriteAsync(source.Reader, writer, ct);
        }
    }
}