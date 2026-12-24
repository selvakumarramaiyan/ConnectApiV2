using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IRoleTypeService
    {
        Task<ServiceResultInfo<RoleTypeSaveResponseDto>> UpsertAsync(RoleTypeRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<PagedResponseDto<RoleTypeResponseDto>>> GetGridAsync(int page = 1, 
            int pageSize = 10,string? search = null, string? sortBy = "RoleName", string? sortDirection = "asc",
            bool? active = true, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<RoleTypeResponseDto>>> GetAllAsync(bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<RoleTypeResponseDto>> GetByIdAsync(int roleId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<RoleTypeDeleteResponseDto>> DeleteAsync(int roleId,
            CancellationToken cancellationToken = default);
    }
}
