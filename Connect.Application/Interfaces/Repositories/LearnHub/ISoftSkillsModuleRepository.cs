using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Domain.Entities.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsModuleRepository
    {
        Task<List<SoftSkillsModuleResponseDto>> GetModulesAsync(CancellationToken cancellationToken = default);
        Task<int> SaveModuleAsync(int vId, int processId, string training, CancellationToken cancellationToken = default);
        Task<TdsMenuListMaster?> GetTrackedModuleByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<bool> IsDuplicateModuleAsync(int processId, string training, int excludeVId, CancellationToken cancellationToken = default);
    }
}
