using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientSopService
    {
        Task<ServiceResultInfo<ClientSopSaveResponseDto>> ClientSopUpsertAsync(ClientSopRequestDto request, IReadOnlyList<ClientFileDto> files,int clientId, int sopId, int userId, string userName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientSopResponseDto>> GetClientSopByIdAsync(int sopId,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientSopResponseDto>>> GetClientSopByClientIdAsync(int clientId,bool includeInactive = false,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientSopDeleteResponseDto>> ClientSopDeleteAsync(int sopId,int clientId,int userId,string userName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSopFileAsync(int sopId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientSopResponseDto>>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default);
    }
}
