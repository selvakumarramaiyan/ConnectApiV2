using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface ICAPALogReportService
    {
        Task<ServiceResultInfo<CAPALogReportStreamDto?>>GetCAPALogReportAsync(CAPALogReportRequestDto request,CancellationToken cancellationToken);
    }
}
