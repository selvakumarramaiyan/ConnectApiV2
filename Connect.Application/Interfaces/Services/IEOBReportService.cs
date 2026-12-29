using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IEOBReportService
    {
        Task<ServiceResultInfo<EOBDailyReportResponseDto?>> GetEOBDailyReportAsync(EOBDailyReportRequestDto request, int actorUserId, CancellationToken cancellationToken);
        Task<ServiceResultInfo<EOBMonthlyReportResponseDto?>> GetEOBMonthlyReportAsync(EOBMonthlyReportRequestDto request, int actorUserId, CancellationToken cancellationToken);
    }
}
