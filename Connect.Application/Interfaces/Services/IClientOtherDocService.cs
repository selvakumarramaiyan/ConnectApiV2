using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;


namespace Connect.Application.Interfaces.Services
{
    public interface IClientOtherDocService
    {
        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientOtherDocFileAsync(int odsId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientOtherDocSaveResponseDto>> ClientOtherDocUpsertAsync(ClientOtherDocRequestDto request, IReadOnlyList<ClientFileDto> files,int ClientId, int odsId, int userId, string userName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientOtherDocResponseDto>> GetClientOtherDocByIdAsync(int odsId, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientOtherDocResponseDto>>> GetClientOtherDocByClientIdAsync(int clientId, bool includeInactive = false,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientOtherDocDeleteResponseDto>> ClientOtherDocDeleteAsync(int odsId, int clientId, int userId, string userName,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientOtherDocResponseDto>>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default);
    }
}
