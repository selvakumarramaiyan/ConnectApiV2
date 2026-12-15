using Connect.Application.Common.Models;
using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientCompiledService
    {
        Task<ServiceResultInfo<ClientProcessSaveResponseDto>> ClientCompiledUpsertAsync(ClientProcessRequestDto request,int clientId, int userID, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessResponseDto>> GetClientCompiledByIdAsync(int compiledId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientProcessResponseDto>>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessDeleteResponseDto>> ClientCompiledDeleteAsync(int compiledId, int clientId, int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientSubProcessSaveResponseDto>> ClientCompiledSubProcessUpsertAsync(ClientSubProcessRequestDto request,int clientId, int ActorUserId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientSubProcessResponseDto>> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientSubProcessResponseDto>>> GetClientCompiledSubProcessByClientIdAsync(int clientId, int? parentId = null, bool includeInactive = false, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<DropdownItemDto>>> GetUserAssignedProcessesAsync(int clientId, int actorUserId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessDeleteResponseDto>> ClientSubProcessDeleteAsync(int compiledId, int clientId, int userId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientProcessResponseDto>>> GetProcessGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientSubProcessResponseDto>>> GetSubProcessGridAsync(int clientId, int? parentId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);


    }
}
