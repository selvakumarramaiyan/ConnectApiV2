using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Data.Common;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Connect.Application.ReportService;

public sealed class ConsolidatedReportService(IConsolidatedReportRepository repository, ILogger<ConsolidatedReportService> logger) : IConsolidatedReportService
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
}


