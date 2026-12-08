using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IUserClientAssignRepository
    {
        Task<List<UserClientAssignResponseDto>> GetAllAsync(int? userId, int? clientId, bool? active, CancellationToken ct);
        Task<UserClientAssignResponseDto?> GetByIdAsync(int id, CancellationToken ct);
        Task<UserClientAssign?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken ct);
        Task<bool> ExistsAsync(int userId, int? excludeId, CancellationToken ct);
        Task AddAsync(UserClientAssign entity, CancellationToken ct);
    }
}
