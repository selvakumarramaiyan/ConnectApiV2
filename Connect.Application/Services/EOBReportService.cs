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
    public class EOBReportService(IEOBReportRepository repository, ILogger<EOBReportService> logger) : IEOBReportService
    {
        public Task<ServiceResultInfo<EOBDailyReportResponseDto?>> GetEOBDailyReportAsync(EOBDailyReportRequestDto request, int actorUserId, CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<EOBDailyReportResponseDto?>(
                async ct =>
                {
                    var result = await repository.GetEOBDailyReportAsync(
                        request,
                        actorUserId,
                        ct);

                    return result;
                },
                data => data is null
                    ? ServiceResultInfo<EOBDailyReportResponseDto?>.ErrorResult(
                        "No data found.",
                        HttpStatusCode.NotFound)
                    : ServiceResultInfo<EOBDailyReportResponseDto?>.SuccessResult(
                        "EOB Daily Report generated successfully.",
                        data),
                logger,
                nameof(GetEOBDailyReportAsync),
                new
                {
                    ActorUserId = actorUserId,
                    request.ClientIDs,
                    request.ProcessorID,
                    request.ProcessDate
                },
                cancellationToken);
        }
        public Task<ServiceResultInfo<EOBMonthlyReportResponseDto?>> GetEOBMonthlyReportAsync(EOBMonthlyReportRequestDto request, int actorUserId, CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<EOBMonthlyReportResponseDto?>(
                async ct =>
                {
                    return await repository.GetEOBMonthlyReportAsync(
                        request,
                        actorUserId,
                        ct);
                },
                data => data is null
                    ? ServiceResultInfo<EOBMonthlyReportResponseDto?>.ErrorResult(
                        "No data found.",
                        HttpStatusCode.NotFound)
                    : ServiceResultInfo<EOBMonthlyReportResponseDto?>.SuccessResult(
                        "EOB Monthly Report generated successfully.",
                        data),
                logger,
                nameof(GetEOBMonthlyReportAsync),
                new
                {
                    ActorUserId = actorUserId,
                    request.ClientIDs,
                    request.ProcessorID,
                    request.Month,
                    request.Year
                },
                cancellationToken);
        }
    }
}
