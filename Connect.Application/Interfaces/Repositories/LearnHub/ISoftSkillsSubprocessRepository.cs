using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Domain.Entities.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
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
        Task<TdsMenuListMaster?> GetTrackedSubprocessByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<bool> IsDuplicateSubprocessAsync(int processId, int? moduleId, string training, int excludeVId, CancellationToken cancellationToken = default);
    }
}
