using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Repositories;

public interface IAnalyticsByProcessorRepository
{
    Task<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>> GetSummaryAsync(
        AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default);

    Task<PagedResponseDto<AnalyticsByProcessorDetailItemDto>> GetDetailsAsync(
        int employeeUserId, AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default);
}
