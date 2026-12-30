using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{

    public interface IClientProfileReportService
    {
        Task<ServiceResultInfo<ClientProfileReportStreamDto?>>GetClientProfileReportAsync(ClientProfileReportRequestDto request,CancellationToken cancellationToken);
    }
}
