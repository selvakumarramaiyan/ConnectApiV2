using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public sealed class UtilizationReportService(IUtilizationReportRepository repository,ILogger<UtilizationReportService> logger): IUtilizationReportService
    {
        public Task<ServiceResultInfo<UtilizationReportStreamDto?>> GetUtilizationReportAsync(UtilizationReportRequestDto request, CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<
                UtilizationReportStreamDto?>(
                async ct =>
                {
                    var reader = await repository.OpenUtilizationReportAsync(
                        request,
                        ct);

                    if (reader is null)
                        return null;

                    var fileName =
                        $"Utilization_Report_{request.FromDate!.Value:yyyyMMdd}_to_{request.ToDate!.Value:yyyyMMdd}.csv";

                    return new UtilizationReportStreamDto(
                        reader,
                        fileName);
                },
                data => data is null
                    ? ServiceResultInfo<UtilizationReportStreamDto?>.ErrorResult(
                        "No data found.",
                        HttpStatusCode.NotFound)
                    : ServiceResultInfo<UtilizationReportStreamDto?>.SuccessResult(
                        "Utilization report ready.",
                        data),
                logger,
                nameof(GetUtilizationReportAsync),
                new
                {
                    request.FromDate,
                    request.ToDate,
                    request.ProcessorIds
                },
                cancellationToken);
        }
    }
}
