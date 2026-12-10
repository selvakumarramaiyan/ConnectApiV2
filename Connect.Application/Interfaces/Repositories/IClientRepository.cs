using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientRepository
    {
        Task AddAsync(Client client, CancellationToken cancellationToken = default);
        Task<Client?> GetTrackedByIdAsync(int clientId, CancellationToken cancellationToken = default);
        Task<ClientDemographicsResponseDto?> GetByIdAsync(int clientId, CancellationToken cancellationToken = default);
        Task<string?> GetClientNameAsync(int clientId, CancellationToken cancellationToken = default);
        Task<PagedResponseDto<ClientDemographicsResponseDto>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default);
        Task<List<ClientDropdownResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ClientHierarchyDeleteResponseDto?> DeleteClientHierarchyAsync( int clientId, int userId, string type, CancellationToken cancellationToken = default);
    }
}
