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
    public sealed class ClientProfileReportService(IClientProfileReportRepository repository,ILogger<ClientProfileReportService> logger): IClientProfileReportService
    {
        public Task<ServiceResultInfo<ClientProfileReportStreamDto?>> GetClientProfileReportAsync(ClientProfileReportRequestDto request,CancellationToken cancellationToken)
        {
            return ServiceExecutionHelper.ExecuteServiceCallAsync<
                ClientProfileReportStreamDto?>(
                async ct =>
                {
                    var reader = await repository.OpenClientProfileReportAsync(
                        request,
                        ct);

                    if (reader is null)
                        return null;

                    var fileName =
                        $"Client_Profile_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    return new ClientProfileReportStreamDto(
                        reader,
                        fileName);
                },
                data => data is null
                    ? ServiceResultInfo<ClientProfileReportStreamDto?>.ErrorResult(
                        "No client profile data found.",
                        HttpStatusCode.NotFound)
                    : ServiceResultInfo<ClientProfileReportStreamDto?>.SuccessResult(
                        "Client profile report ready.",
                        data),
                logger,
                nameof(GetClientProfileReportAsync),
                new
                {
                    request.ClientIds
                },
                cancellationToken);
        }
    }
}
