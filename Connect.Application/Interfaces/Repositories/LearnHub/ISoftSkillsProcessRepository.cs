using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Domain.Entities.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsProcessRepository
    {
        Task<List<SoftSkillsProcessResponseDto>> GetProcessesAsync(CancellationToken cancellationToken = default);
        Task<TdsMenuListMaster?> GetTrackedProcessByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task AddProcessAsync(TdsMenuListMaster process, CancellationToken cancellationToken = default);
        Task<bool> ProcessExistsAsync(int vId, CancellationToken cancellationToken = default);
        Task<bool> IsDuplicateProcessAsync(string training, int excludeVId, CancellationToken cancellationToken = default);
        Task<SoftSkillsDeleteResultDto?> DeleteAsync(string deleteType, int vId, CancellationToken cancellationToken = default);
    }
}
