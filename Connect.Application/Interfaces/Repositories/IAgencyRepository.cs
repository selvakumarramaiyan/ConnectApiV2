using Connect.Application.DTOs.Responses;

namespace Connect.Infrastructure.Repositories
{
    public interface IAgencyRepository
    {
        Task<(List<AgencyResponseDto> Items, int TotalCount)> GetGridAsync(int page, int pageSize,
            string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
        Task<AgencyResponseDto?> GetByIdAsync(int agencyId, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNameAsync(string agencyName, int? excludeAgencyId = null, CancellationToken cancellationToken = default);
        Task<AgencyResponseDto> AddAsync(string agencyName, CancellationToken cancellationToken = default);
        Task<AgencyResponseDto?> UpdateAsync(int agencyId, string agencyName, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int agencyId, CancellationToken cancellationToken = default);
    }
}
