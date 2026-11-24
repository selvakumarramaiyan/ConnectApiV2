using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsSubprocessService
    {
        Task<ServiceResultInfo<List<SoftSkillsSubprocessResponseDto>>> GetSubprocessesAsync(
        CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<SoftSkillsModuleResponseDto>>> GetModulesByProcessAsync(
            int processId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>> SaveSubprocessAsync(
            SoftSkillsSubprocessRequestDto request,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<SoftSkillsSubprocessDeleteResponseDto>> DeleteSubprocessAsync(
            int vId, CancellationToken cancellationToken = default);
    }
}
