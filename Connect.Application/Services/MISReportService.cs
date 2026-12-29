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
    public sealed class MISReportService( IMISReportRepository repository, ILogger<MISReportService> logger) : IMISReportService
    {
        public Task<ServiceResultInfo<MISReportStreamDto?>>GetMISReportAsync(MISReportRequestDto request,CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<
                MISReportStreamDto?>(
                async ct =>
                {
                    var reader = await repository.OpenMISReportAsync(
                        request,
                        ct);

                    if (reader is null)
                        return null;

                    var fileName =
                        $"MIS_Report_Action_{request.Action}" +
                        $"_{request.Year ?? DateTime.Now.Year}" +
                        $"_{request.Month?.ToString("D2") ?? "All"}.csv";

                    return new MISReportStreamDto(
                        reader,
                        fileName);
                },
                data => data is null
                    ? ServiceResultInfo<MISReportStreamDto?>.ErrorResult(
                        "No data found.",
                        HttpStatusCode.NotFound)
                    : ServiceResultInfo<MISReportStreamDto?>.SuccessResult(
                        "MIS report ready.",
                        data),
                logger,
                nameof(GetMISReportAsync),
                new
                {
                    request.Action,
                    request.Month,
                    request.Year,
                    request.ClientIds,
                    request.ProcessIds
                },
                cancellationToken);
        }
    }

}
