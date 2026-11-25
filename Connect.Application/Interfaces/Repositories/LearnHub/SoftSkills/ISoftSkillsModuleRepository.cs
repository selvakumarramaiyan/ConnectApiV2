using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsModuleRepository
    {
        Task<List<SoftSkillsModuleResponseDto>> GetModulesAsync(CancellationToken cancellationToken = default);
        Task<int> SaveModuleAsync(int vId, int processId, string training, CancellationToken cancellationToken = default);
        Task<TdsMenuListMaster?> GetTrackedModuleByIdAsync(int vId, CancellationToken cancellationToken = default);
    }
}
