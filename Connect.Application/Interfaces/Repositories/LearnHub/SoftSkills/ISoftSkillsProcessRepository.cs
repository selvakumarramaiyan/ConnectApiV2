using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsProcessRepository
    {
        Task<List<SoftSkillsProcessResponseDto>> GetProcessesAsync(CancellationToken cancellationToken = default);
        Task<TdsMenuListMaster?> GetTrackedProcessByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task AddProcessAsync(TdsMenuListMaster process, CancellationToken cancellationToken = default);
        Task<bool> DeleteProcessAsync(int vId, CancellationToken cancellationToken = default);
        Task<bool> ProcessExistsAsync(int vId, CancellationToken cancellationToken = default);
    }
}
