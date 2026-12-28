using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<ServiceResultInfo<PagedResponseDto<HoursAvailabilityResponseDto>>> GetGridAsync(
            int clientId, int year, int page = 1, int pageSize = 50, string? search = null,
            string? sortBy = "MonthId", string? sortDirection = "asc", bool? active = false,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<RequiredFteResponseDto>> GetRequiredFteAsync(int clientId,int year,CancellationToken cancellationToken = default);
    }
}
