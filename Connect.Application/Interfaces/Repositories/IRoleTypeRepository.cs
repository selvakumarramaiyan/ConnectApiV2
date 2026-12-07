using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IRoleTypeRepository
    {
        Task AddAsync(RoleType role, CancellationToken cancellationToken = default);
        Task<RoleType?> GetTrackedByIdAsync(int roleId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNameAsync(string roleName, int? excludeId, CancellationToken cancellationToken = default);
        Task<PagedResponseDto<RoleTypeResponseDto>> GetGridAsync(int page, int pageSize, string? search,
            string? sortBy, string? sortDirection, bool? active = false, CancellationToken cancellationToken = default);
        Task<RoleTypeResponseDto?> GetByIdAsync(int roleId, CancellationToken cancellationToken = default);
    }
}
