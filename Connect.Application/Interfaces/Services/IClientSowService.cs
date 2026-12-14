using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientSowService
    {
        Task<ServiceResultInfo<ClientSowSaveResponseDto>> ClientSowUpsertAsync(ClientSowRequestDto request, IReadOnlyList<ClientFileDto> files, int clientId, int SowID, int userID, string Username, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientSowResponseDto>> GetClientSowByIdAsync(int sowId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientSowResponseDto>>> GetClientSowByClientIdAsync(int clientId, int? processId = null, bool includeInactive = false,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientSowDeleteResponseDto>> ClientSowDeleteAsync(int sowId, int clientId, int userId, string userName,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSowFileAsync(int sowId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientSowResponseDto>>> GetGridAsync( int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, int? processId, CancellationToken cancellationToken = default);
    }
}
