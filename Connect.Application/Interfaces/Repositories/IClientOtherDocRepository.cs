using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;


namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientOtherDocRepository
    {
        Task AddClientOtherDocAsync(ClientOtherDoc doc, CancellationToken cancellationToken = default);
        Task<ClientOtherDoc?> GetTrackedClientOtherDocByIdAsync(int odsId, int clientId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<ClientOtherDocResponseDto?> GetClientOtherDocByIdAsync(int odsId, CancellationToken cancellationToken = default);
        Task<List<ClientOtherDocResponseDto>> GetClientOtherDocsAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default);
    }
}
