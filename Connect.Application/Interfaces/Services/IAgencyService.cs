using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IAgencyService
    {
        Task<ServiceResultInfo<PagedResponseDto<AgencyResponseDto>>> GetGridAsync(int page = 1, int pageSize = 10,
            string? search = null, string? sortBy = "AgencyName", string? sortDirection = "asc",
            bool? active = true, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<AgencyResponseDto>> GetByIdAsync(int agencyId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<AgencyResponseDto>> SaveAsync(AgencySaveRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<bool>> DeleteAsync(int agencyId, CancellationToken cancellationToken = default);
    }
}
