using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsSubprocessRepository
    {
        Task<List<SoftSkillsSubprocessResponseDto>> GetSubprocessesAsync(
        CancellationToken cancellationToken = default);

        Task<List<SoftSkillsModuleResponseDto>> GetModulesByProcessAsync(
            int processId,
            CancellationToken cancellationToken = default);

        Task<SoftSkillsSubprocessResultDto> SaveSubprocessAsync(int vId, int processId, int? moduleId, string training,
            bool isVideo, string? videoId, CancellationToken cancellationToken = default);
    }
}
