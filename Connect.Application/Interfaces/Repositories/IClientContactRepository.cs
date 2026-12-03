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
    }
}
