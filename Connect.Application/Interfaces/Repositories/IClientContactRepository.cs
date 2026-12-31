using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientContactRepository
    {
        Task ClientContactAddAsync(ClientContact contact, CancellationToken cancellationToken = default);
        Task<ClientContact?> GetTrackedClientContactActiveAsync(int ccid, int clientId, CancellationToken cancellationToken = default);
        Task<ClientContactResponseDto?> GetClientContactByIdAsync(int ccid, CancellationToken cancellationToken = default);
        Task<List<ClientContactResponseDto>> GetClientContactByClientIdAsync(int clientId, CancellationToken cancellationToken = default);
        Task<PagedResponseDto<ClientContactResponseDto>> GetGridAsync(int clientId,int page,int pageSize,string? search,string? sortBy,string? sortDirection, bool? active ,CancellationToken cancellationToken = default);
        Task<List<ClientContactDropdownResponseDto>> GetClientContactDropdownAsync(int clientId, CancellationToken cancellationToken = default);
    }
}
