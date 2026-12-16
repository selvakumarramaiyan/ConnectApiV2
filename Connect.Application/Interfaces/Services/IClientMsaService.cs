using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientMsaService
    {
        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientMsaFileAsync(int msaId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientMsaSaveResponseDto>> ClientMsaUpsertAsync(ClientMsaRequestDto request, IReadOnlyList<ClientFileDto> files,int clientId, int msaId, int userId, string userName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientMsaResponseDto>> GetClientMsaByIdAsync(int msaId,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientMsaResponseDto>>> GetClientMsaByClientIdAsync(int clientId, bool includeInactive = false,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientMsaDeleteResponseDto>> ClientMsaDeleteAsync(int msaId, int clientId, int userId, string userName,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientMsaResponseDto>>> GetGridAsync(int clientId,int page,int pageSize,string? search,string? sortBy,string? sortDirection,bool includeInactive,CancellationToken cancellationToken = default);

    }
}
