using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IUtilizationReportService
    {
        Task<ServiceResultInfo<UtilizationReportStreamDto?>>GetUtilizationReportAsync(UtilizationReportRequestDto request,CancellationToken cancellationToken);
    }
}
