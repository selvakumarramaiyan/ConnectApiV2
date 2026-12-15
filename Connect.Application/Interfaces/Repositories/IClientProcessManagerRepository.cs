using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientProcessManagerRepository
    {
        Task<List<ClientProcessManagerResponseDto>> GetAllAsync(int? clientId, int? processId, int? managerUserId, int? userId, bool? active, CancellationToken ct);
        Task<ClientProcessManagerResponseDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<ClientProcessManager?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken ct);
        Task<bool> ExistsAsync(int clientId, int processId, int managerUserId, int userId, int? excludeId, CancellationToken ct);
        Task AddAsync(ClientProcessManager entity, CancellationToken ct);
        Task<PagedResponseDto<ClientProcessManagerResponseDto>> GetGridAsync(int? clientId, int? processId, int? managerUserId, int? userId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
    }
}
