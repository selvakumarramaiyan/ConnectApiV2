
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.ReportService;

namespace Connect.Application.Interfaces.Services
{
    public interface IReportService
    {
        Task<ServiceResultInfo<ConsolidatedReportStreamDto?>> GetConsolidatedReportAsync(ConsolidatedReportRequestDto request, int actorUserId, string actorRoleId, CancellationToken cancellationToken);
        Task<ServiceResultInfo<EOBDailyReportResponseDto?>> GetEOBDailyReportAsync(EOBDailyReportRequestDto request,int actorUserId,CancellationToken cancellationToken);
    }
}
