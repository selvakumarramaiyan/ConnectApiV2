using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;
namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientActivityRepository
    {
        Task AddClientActivityAsync(ActivityMaster activity, CancellationToken cancellationToken = default);
        Task<ActivityMaster?> GetTrackedClientActivityByIdAsync(int aid, int clientId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<ClientActivityResponseDto?> GetClientActivityByIdAsync(int aid, CancellationToken cancellationToken = default);
        Task<List<ClientActivityResponseDto>> GetClientActivitiesAsync(int clientId, int? processId, int? subProcessId, bool includeInactive, CancellationToken cancellationToken = default);
        Task<bool> IsDuplicateActivityAsync(int clientId, int? processId, int? subProcessId, string activityName, int excludeAid = 0, CancellationToken cancellationToken = default);
        Task<PagedResponseDto<ClientActivityResponseDto>> GetActivityGridAsync(int clientId, int? processId, int? subProcessId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool? active, CancellationToken cancellationToken = default);
    }
}
