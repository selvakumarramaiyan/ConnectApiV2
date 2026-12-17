using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services;

public interface IAnalyticsByProcessorService
{
    Task<ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>> GetSummaryAsync(
        AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default);

    Task<ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>> GetDetailsAsync(
        int employeeUserId, AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default);
}
