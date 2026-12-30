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
    public sealed class CAPALogReportService(  ICAPALogReportRepository repository, ILogger<CAPALogReportService> logger): ICAPALogReportService
    {
        public Task<ServiceResultInfo<CAPALogReportStreamDto?>>GetCAPALogReportAsync(CAPALogReportRequestDto request,CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<
                CAPALogReportStreamDto?>(
                async ct =>
                {
                    var reader =
                        await repository.OpenCAPALogReportAsync(
                            request,
                            ct);

                    if (reader is null)
                        return null;

                    var fileName =
                        $"CAPA_Log_Report_{request.FromDate:MMddyyyy}_to_{request.ToDate:MMddyyyy}.xlsx";

                    return new CAPALogReportStreamDto(
                        reader,
                        fileName);
                },
                data => data is null
                    ? ServiceResultInfo<CAPALogReportStreamDto?>.ErrorResult(
                        "No CAPA records found for the selected filters.",
                        HttpStatusCode.NotFound)
                    : ServiceResultInfo<CAPALogReportStreamDto?>.SuccessResult(
                        "CAPA Log Report generated successfully.",
                        data),
                logger,
                nameof(GetCAPALogReportAsync),
                new
                {
                    request.LoggedInUserId,
                    request.RoleId,
                    request.FromDate,
                    request.ToDate,
                    request.ClientIds,
                    request.ProcessorIds,
                    request.IssueTypes,
                    request.Statuses
                },
                cancellationToken);
        }
    }
}
