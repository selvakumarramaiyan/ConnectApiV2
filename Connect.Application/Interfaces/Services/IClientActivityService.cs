using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientActivityService
    {
        Task<ServiceResultInfo<ClientActivitySaveResponseDto>> ClientActivityUpsertAsync(ClientActivityRequestDto request, int clientId, int UserId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientActivityResponseDto>> GetClientActivityByIdAsync(int aid, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientActivityResponseDto>>> GetClientActivityByClientIdAsync(int clientId, int? processId = null, int? subProcessId = null, bool includeInactive = false, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientActivityDeleteResponseDto>> ClientActivityDeleteAsync(int aid, int clientId, int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientActivityResponseDto>>> GetActivityGridAsync(int clientId, int? processId, int? subProcessId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
    }
}
