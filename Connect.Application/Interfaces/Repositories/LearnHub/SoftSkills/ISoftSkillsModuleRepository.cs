using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsModuleRepository
    {
        Task<List<SoftSkillsModuleResponseDto>> GetModulesAsync(CancellationToken cancellationToken = default);
        Task<int> SaveModuleAsync(int vId, int processId, string training, CancellationToken cancellationToken = default);
    }
}
