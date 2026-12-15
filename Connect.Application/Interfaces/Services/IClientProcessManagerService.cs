using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientProcessManagerService
    {
        Task<ServiceResultInfo<List<ClientProcessManagerResponseDto>>> GetAllAsync( int? clientId, int? processId, int? managerUserId, int? userId, bool? active, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessManagerResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessManagerSaveResponseDto>> UpsertAsync(ClientProcessManagerRequestDto request, int actorUserId, string actorUsername, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessManagerDeleteResponseDto>> DeleteAsync(int id, int actorUserId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientProcessManagerResponseDto>>> GetGridAsync(int? clientId, int? processId, int? managerUserId, int? userId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
    }
}
