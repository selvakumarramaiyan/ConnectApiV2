using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsProcessService
    {
        Task<ServiceResultInfo<List<SoftSkillsProcessResponseDto>>> GetProcessesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsProcessResponseDto>> SaveProcessAsync(
            SoftSkillsProcessRequestDto request, CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<SoftSkillsProcessDeleteResultDto>> DeleteProcessAsync(int vId,
            CancellationToken cancellationToken = default);
    }
}
