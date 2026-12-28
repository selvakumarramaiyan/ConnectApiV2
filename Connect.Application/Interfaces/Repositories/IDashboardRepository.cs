using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<PagedResponseDto<HoursAvailabilityResponseDto>> GetGridAsync(int clientId, int year,
           int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active,
           CancellationToken cancellationToken = default);
        Task<RequiredFteResponseDto?> GetRequiredFteAsync(int clientId,int year,CancellationToken cancellationToken = default);
    }
}
