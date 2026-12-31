using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;


namespace Connect.Application.Interfaces.Services
{
    public interface IClientContactService
    {
        Task<ServiceResultInfo<ClientContactSaveResponseDto>> ClientContactUpsertAsync(ClientContactRequestDto request, int clientId, int ActorUserId, string ActorUsername, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientContactResponseDto>> GetClientContactByIdAsync(int ccid,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientContactResponseDto>>> GetClientContactByClientIdAsync(int clientId,CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientContactDeleteResponseDto>> ClientContactDeleteAsync(int ccid, int clientId, int userId, string userName, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientContactResponseDto>>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<List<ClientContactDropdownResponseDto>>> GetClientContactDropdownAsync(int clientId, CancellationToken cancellationToken = default);
    }
}
